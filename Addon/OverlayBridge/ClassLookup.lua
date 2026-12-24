local classes = {}
local function secret(v) return issecretvalue and issecretvalue(v) end
local function key(name)
    if type(name) ~= "string" or secret(name) then return nil end
    return string.lower(Ambiguate(name, "none"))
end
local function remember(name, class)
    local k = key(name)
    if k and type(class) == "string" and not secret(class) then classes[k] = class end
end
local function refresh()
    if not GetNumGuildMembers or not GetGuildRosterInfo then return end
    for i = 1, GetNumGuildMembers() do
        local name, _, _, _, _, _, _, _, _, _, class = GetGuildRosterInfo(i)
        remember(name, class)
    end
end
local frame = CreateFrame("Frame")
frame:RegisterEvent("GUILD_ROSTER_UPDATE")
frame:RegisterEvent("PLAYER_LOGIN")
frame:SetScript("OnEvent", function(_, event)
    refresh()
    if event == "PLAYER_LOGIN" and IsInGuild and IsInGuild() and GuildRoster then GuildRoster() end
end)
local function unitClass(unit, sender)
    if not UnitExists(unit) or not UnitIsPlayer(unit) then return nil end
    local name, realm = UnitFullName(unit)
    if not name or secret(name) or (realm and secret(realm)) then return nil end
    local full = realm and realm ~= "" and (name .. "-" .. realm) or name
    if key(full) ~= key(sender) then return nil end
    local _, class = UnitClass(unit)
    remember(full, class)
    return class
end
function ForeverTranslatorSenderClass(sender, guid)
    if guid and not secret(guid) and GetPlayerInfoByGUID then
        local ok, _, class = pcall(GetPlayerInfoByGUID, guid)
        if ok and class and not secret(class) then remember(sender, class); return class end
    end
    local cached = classes[key(sender) or ""]
    if cached then return cached end
    for _, unit in ipairs({"target", "mouseover", "focus"}) do
        local class = unitClass(unit, sender)
        if class then return class end
    end
    -- Limit unit lookups to the players actually in the current group.
    local count = GetNumGroupMembers and GetNumGroupMembers() or 0
    if secret(count) or type(count) ~= "number" then count = 0 end
    local raid = IsInRaid and IsInRaid()
    if secret(raid) then raid = false end
    if raid then
        for i = 1, math.min(count, 40) do
            local class = unitClass("raid" .. i, sender)
            if class then return class end
        end
    else
        for i = 1, math.min(math.max(count - 1, 0), 4) do
            local class = unitClass("party" .. i, sender)
            if class then return class end
        end
    end
    return "UNKNOWN"
end
