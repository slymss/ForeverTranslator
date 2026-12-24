local frame = CreateFrame("Frame", nil, UIParent)
frame:SetFrameStrata("TOOLTIP")
frame:SetFrameLevel(1000)
local function updatePixelScale()
    local parentScale = UIParent:GetEffectiveScale()
    local _, physicalHeight = GetPhysicalScreenSize()
    if not parentScale or parentScale <= 0 or not physicalHeight or physicalHeight <= 0 then return end
    -- WoW UI coordinates are based on a 768-unit screen height, not pixels.
    frame:SetScale((768 / physicalHeight) / parentScale)
end
updatePixelScale()
-- Leave room for window borders, which can cover the outermost screen pixels.
frame:SetPoint("BOTTOMRIGHT", UIParent, "BOTTOMRIGHT", -4, 4)
frame:SetSize(16, 16)
local pixels, pixelValues = {}, {}
for i = 0, 254 do
    local t = frame:CreateTexture(nil, "OVERLAY")
    t:SetSize(1, 1)
    t:SetPoint("TOPLEFT", frame, "TOPLEFT", i % 16, -math.floor(i / 16))
    pixels[i + 1] = t
end
local lastDrawn
local function draw(packet)
    if packet == lastDrawn then return end
    lastDrawn = packet
    for i, t in ipairs(pixels) do
        local n = i - 1
        local byte = packet:byte(math.floor(n / 3) + 1) or 0
        local bits = math.floor(byte / 2 ^ ((n % 3) * 3)) % 8
        if pixelValues[i] ~= bits then
            pixelValues[i] = bits
            t:SetColorTexture(bits % 2, math.floor(bits / 2) % 2, math.floor(bits / 4) % 2, 1)
        end
    end
end
local queue, active, id, index, cycle, elapsed = {}, nil, math.random(1, 60000), 0, 0, 0
local history, replay, activeReplay = {}, 0, false
-- The companion cannot be detected from Lua. Start with normal chat enabled.
local enabled = false
BINDING_HEADER_FOREVEROVERLAY = "Forever Translator"
BINDING_NAME_FOREVEROVERLAY_TOGGLE = "Включить или выключить перевод исходящих"
local lastDraft, lastEdit
local function enqueue(data)
    if #data > 1232 or #queue >= 30 then return false end
    id = id % 65535 + 1
    local entry = {data=data, id=id}
    if data:sub(1,5) == "!OUT\t" or data:sub(1,6) == "!TEST\t" then
        table.insert(queue, 1, entry)
        if activeReplay then active = nil end
    else table.insert(queue, entry) end
    if data:sub(1,5) ~= "!OUT\t" and data:sub(1,8) ~= "!STATUS\t" and data:sub(1,6) ~= "!TEST\t" then
        table.insert(history, entry)
        if #history > 20 then table.remove(history, 1) end
    end
    return true
end
local function notice(text)
    DEFAULT_CHAT_FRAME:AddMessage("|cff60d0ffFT|r " .. text)
end
local function allowOutgoingIntercept()
    -- Preserve native chat on battlegrounds and in arenas.
    local inside, kind = IsInInstance()
    if inside and (kind == "pvp" or kind == "arena") then return false end
    return enabled
end
local pendingDrafts = setmetatable({}, {__mode="k"})
local function requestTranslation(edit, text)

    local previous = pendingDrafts[edit]
    if previous and previous.text == text and GetTime() - previous.time < 20 then
        notice("Перевод уже запрошен. После готовности вставь его в поле.")
        edit:HighlightText()
        return
    end
    if not enqueue("!OUT\t" .. text) then
        notice("Очередь заполнена или текст слишком длинный. Черновик оставлен в чате.")
        return
    end
    pendingDrafts[edit] = {text=text, time=GetTime()}
    lastDraft, lastEdit = text, edit
    -- Keep the edit box open. Pasting replaces the selected draft; Enter sends it normally.
    edit:HighlightText()
end
local nativeHooks = {}
local function inPvPInstance()
    local inside, kind = IsInInstance()
    return inside and (kind == "pvp" or kind == "arena")
end
local function detachChatHooks()
    if InCombatLockdown() then frame:RegisterEvent("PLAYER_REGEN_ENABLED"); return end
    for edit, hook in pairs(nativeHooks) do
        if edit:GetScript("OnEnterPressed") == hook.wrapper then edit:SetScript("OnEnterPressed", hook.original) end
        nativeHooks[edit] = nil
    end
end
local function installNativeHooks()
    if not enabled or InCombatLockdown() or inPvPInstance() then return end
    for i = 1, (NUM_CHAT_WINDOWS or 10) do
        local edit = _G["ChatFrame" .. i .. "EditBox"]
        if edit and not nativeHooks[edit] then
            local original = edit:GetScript("OnEnterPressed")
            if original then
                local wrapper = function(self, ...)
                    local text = self:GetText()
                    if allowOutgoingIntercept() and text and text:sub(1,1) ~= "/" and text:find("[\208\209]") then
                        requestTranslation(self, text)
                        return
                    end
                    return original(self, ...)
                end
                edit:SetScript("OnEnterPressed", wrapper)
                nativeHooks[edit] = {original=original, wrapper=wrapper}
            end
        end
    end
end
local function packet(number, part, total, body, replayed)
    if replayed then total = total + 128 end
    local hi, lo = math.floor(number / 256), number % 256
    local sum = hi + lo + part + total + #body
    for i = 1, #body do sum = sum + body:byte(i) end
    return "FT" .. string.char(hi, lo, part, total, #body, sum % 256) .. body
end
local function nextFrame()
    if not active and (#queue > 0 or #history > 0) then
        if #queue > 0 then active = table.remove(queue, 1); activeReplay = false
        else
            replay = replay % #history + 1
            active = history[#history - replay + 1]; activeReplay = true
        end
        index, cycle = 0, 0
    end
    if not active then draw(packet(0, 0, 0, "")) return end
    local total = math.ceil(#active.data / 77)
    draw(packet(active.id, index, total, active.data:sub(index * 77 + 1, index * 77 + 77), activeReplay))
    index = index + 1
    if index >= total then
        index = 0
        cycle = cycle + 1
        local repeats = (active.data:sub(1,5) == "!OUT\t" or active.data:sub(1,6) == "!TEST\t") and 3 or 1
        if cycle >= repeats then active = nil end
    end
end
draw(packet(0, 0, 0, ""))
local function secret(v) return issecretvalue and issecretvalue(v) end
for _, ch in ipairs({"SAY","YELL","PARTY","PARTY_LEADER","GUILD","WHISPER"}) do
    frame:RegisterEvent("CHAT_MSG_" .. ch)
end
for _, ch in ipairs({"INSTANCE_CHAT", "INSTANCE_CHAT_LEADER", "BATTLEGROUND", "BATTLEGROUND_LEADER", "AFK", "DND"}) do
    pcall(frame.RegisterEvent, frame, "CHAT_MSG_" .. ch)
end
frame:RegisterEvent("PLAYER_LOGIN")
pcall(frame.RegisterEvent, frame, "UI_SCALE_CHANGED")
pcall(frame.RegisterEvent, frame, "DISPLAY_SIZE_CHANGED")
frame:RegisterEvent("PLAYER_ENTERING_WORLD")
frame:RegisterEvent("PLAYER_LEAVING_WORLD")
frame:SetScript("OnEvent", function(_, event, message, sender, ...)
    if event == "UI_SCALE_CHANGED" or event == "DISPLAY_SIZE_CHANGED" then
        updatePixelScale()
        return
    end
    if event == "PLAYER_LOGIN" then
        if ChatTranslatorDB then ChatTranslatorDB.inbound = false end
        if ChatTranslatorDB then ChatTranslatorDB.out = false end
        if not InCombatLockdown() then
            SetOverrideBinding(frame, true, "F8", "FOREVEROVERLAY_TOGGLE")
        else
            frame:RegisterEvent("PLAYER_REGEN_ENABLED")
        end
        installNativeHooks()
        return
    end
    if event == "PLAYER_LEAVING_WORLD" then detachChatHooks(); return end
    if event == "PLAYER_ENTERING_WORLD" then
        if not enabled or inPvPInstance() then detachChatHooks() else installNativeHooks() end
        return
    end
    if event == "PLAYER_REGEN_ENABLED" then
        if not enabled or inPvPInstance() then detachChatHooks() else installNativeHooks() end
        SetOverrideBinding(frame, true, "F8", "FOREVEROVERLAY_TOGGLE")
        frame:UnregisterEvent("PLAYER_REGEN_ENABLED")
        return
    end
    if secret(message) or secret(sender) then return end
    if type(message) ~= "string" or type(sender) ~= "string" then return end
    if not message:find("[A-Za-z]") or message:find("[\208\209]") then return end
    if Ambiguate(sender, "none") == UnitName("player") then return end
    local channel = event:sub(10)
    if channel == "AFK" or channel == "DND" then
        if channel == "AFK" and message:lower():match("^%s*abs%s*$") then message = "AFK" end
        channel = "WHISPER"
    end
    if channel == "PARTY_LEADER" then channel = "PARTY" end
    if channel == "INSTANCE_CHAT" or channel == "INSTANCE_CHAT_LEADER" or channel == "BATTLEGROUND" or channel == "BATTLEGROUND_LEADER" then channel = "PARTY" end
    local class = ForeverTranslatorSenderClass(sender, select(10, ...))
    local data = channel .. "|" .. class .. "|" .. sender .. "\t" .. message
    enqueue(data)
end)
function ForeverOverlayToggle()
    enabled = not enabled
    if enabled then
        if InCombatLockdown() then frame:RegisterEvent("PLAYER_REGEN_ENABLED") else installNativeHooks() end
    else detachChatHooks() end
    notice(enabled and "Автоперевод включён." or "Автоперевод выключен.")
end
-- Read-only diagnostic; does not send a chat message.
SLASH_FOREVEROVERLAYSTATUS1 = "/ftstatus"
SlashCmdList.FOREVEROVERLAYSTATUS = function()
    if not C_ChatInfo or not C_ChatInfo.InChatMessagingLockdown then
        notice("Клиент не предоставляет проверку ограничения чата.")
        return
    end
    local ok, locked = pcall(C_ChatInfo.InChatMessagingLockdown)
    if not ok then notice("Не удалось проверить ограничение чата.")
    elseif locked then notice("Клиент сообщает: отправка в чат ограничена.")
    else notice("Клиент сообщает: общего ограничения чата нет.") end
end
SLASH_FOREVEROVERLAYTEST1 = "/fttest"
SlashCmdList.FOREVEROVERLAYTEST = function()
    if enqueue("!TEST\tПроверка связи переводчика с игрой.") then
        notice("Проверка запущена. Результат появится в приложении.")
    else notice("Очередь переводчика заполнена.") end
end
SLASH_FOREVEROVERLAYTRANSLATE1 = "/fttranslate"
SLASH_FOREVEROVERLAYTRANSLATE2 = "/tr"
SlashCmdList.FOREVEROVERLAYTRANSLATE = function(text)
    if not text or not text:find("%S") then notice("Укажи текст после /fttranslate."); return end
    if enqueue("!OUT\t" .. text) then notice("Запрос перевода отправлен в приложение.")
    else notice("Очередь заполнена или текст слишком длинный.") end
end
SLASH_FOREVEROVERLAYTOGGLE1 = "/fttoggle"
SlashCmdList.FOREVEROVERLAYTOGGLE = ForeverOverlayToggle
SLASH_FOREVEROVERLAYDRAFT1 = "/ftdraft"
SlashCmdList.FOREVEROVERLAYDRAFT = function()
    if not lastDraft or not lastEdit then notice("Черновика нет.") return end
    ChatEdit_ActivateChat(lastEdit)
    lastEdit:SetText(lastDraft)
end
local lastSentStatus, statusElapsed, statusAge = nil, 0, 0
local function updateChatStatus()
    local status = "unknown"
    if C_ChatInfo and C_ChatInfo.InChatMessagingLockdown then
        local ok, locked = pcall(C_ChatInfo.InChatMessagingLockdown)
        if ok and type(locked) == "boolean" then status = locked and "locked" or "open" end
    end
    if (status ~= lastSentStatus or statusAge >= 15) and enqueue("!STATUS\t" .. status) then lastSentStatus = status; statusAge = 0 end
end
frame:SetScript("OnUpdate", function(_, dt)
    statusElapsed = statusElapsed + dt; statusAge = statusAge + dt
    if statusElapsed >= 2 then statusElapsed = 0; updateChatStatus() end
    elapsed = elapsed + dt
    if elapsed >= 0.5 then elapsed = 0; nextFrame() end
end)
