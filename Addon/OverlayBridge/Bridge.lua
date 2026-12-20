local frame = CreateFrame("Frame", nil, UIParent)
frame:SetFrameStrata("TOOLTIP")
frame:SetFrameLevel(1000)
frame:SetScale(1 / UIParent:GetEffectiveScale())
frame:SetPoint("BOTTOMRIGHT", UIParent, "BOTTOMRIGHT", 0, 0)
frame:SetSize(16, 16)
local pixels = {}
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
        local bits = math.floor(byte / 2 ^ ((n % 3) * 3))
        t:SetColorTexture(bits % 2, math.floor(bits / 2) % 2, math.floor(bits / 4) % 2, 1)
    end
end
local queue, active, id, index, cycle, elapsed = {}, nil, math.random(1, 60000), 0, 0, 0
local history, replay = {}, 0
local enabled = true
BINDING_HEADER_FOREVEROVERLAY = "Forever Translator"
BINDING_NAME_FOREVEROVERLAY_TOGGLE = "Включить или выключить перевод исходящих"
local lastDraft, lastEdit, lastWasWim
local function enqueue(data)
    if #data > 1232 or #queue >= 30 then return false end
    id = id % 65535 + 1
    local entry = {data=data, id=id}
    table.insert(queue, entry)
    if data:sub(1,5) ~= "!OUT\t" then
        table.insert(history, entry)
        if #history > 20 then table.remove(history, 1) end
    end
    return true
end
local function notice(text)
    DEFAULT_CHAT_FRAME:AddMessage("|cff60d0ffFT|r " .. text)
end
local wimWrapped = setmetatable({}, {__mode="k"})
local function attachWim()
    if not WIM or not GetCurrentKeyBoardFocus then return end
    local edit = GetCurrentKeyBoardFocus()
    if not edit or edit.widgetName ~= "msg_box" then return end
    local parent = edit:GetParent()
    if not parent or parent.type ~= "whisper" then return end
    local original = edit:GetScript("OnEnterPressed")
    if not original or wimWrapped[edit] == original then return end
    local wrapper = function(self, ...)
        local text = self:GetText()
        if enabled and text and text:sub(1,1) ~= "/" and text:find("[\208\209]") then
            if enqueue("!OUT\t" .. text) then
                lastDraft, lastEdit, lastWasWim = text, self, true
                self:SetText("")
            else
                notice("Очередь заполнена или текст слишком длинный. Черновик оставлен в чате.")
            end
            return
        end
        return original(self, ...)
    end
    wimWrapped[edit] = wrapper
    edit:SetScript("OnEnterPressed", wrapper)
end
local function packet(number, part, total, body)
    local hi, lo = math.floor(number / 256), number % 256
    local sum = hi + lo + part + total + #body
    for i = 1, #body do sum = sum + body:byte(i) end
    return "FT" .. string.char(hi, lo, part, total, #body, sum % 256) .. body
end
local function nextFrame()
    if not active and (#queue > 0 or (enabled and #history > 0)) then
        if #queue > 0 then active = table.remove(queue, 1)
        else
            replay = replay % #history + 1
            active = history[#history - replay + 1]
        end
        index, cycle = 0, 0
    end
    if not active then draw(packet(0, 0, 0, "")) return end
    local total = math.ceil(#active.data / 77)
    draw(packet(active.id, index, total, active.data:sub(index * 77 + 1, index * 77 + 77)))
    index = index + 1
    if index >= total then
        index = 0
        cycle = cycle + 1
        local repeats = active.data:sub(1,5) == "!OUT\t" and 2 or 1
        if cycle >= repeats then active = nil end
    end
end
draw(packet(0, 0, 0, ""))
local function secret(v) return issecretvalue and issecretvalue(v) end
for _, ch in ipairs({"SAY","YELL","PARTY","PARTY_LEADER","GUILD","WHISPER"}) do
    frame:RegisterEvent("CHAT_MSG_" .. ch)
end
frame:RegisterEvent("PLAYER_LOGIN")
frame:SetScript("OnEvent", function(_, event, message, sender, ...)
    if event == "PLAYER_LOGIN" then
        if ChatTranslatorDB then ChatTranslatorDB.inbound = false end
        if ChatTranslatorDB then ChatTranslatorDB.out = false end
        if not InCombatLockdown() then
            SetOverrideBinding(frame, true, "F8", "FOREVEROVERLAY_TOGGLE")
        else
            frame:RegisterEvent("PLAYER_REGEN_ENABLED")
        end
        for i = 1, (NUM_CHAT_WINDOWS or 10) do
            local edit = _G["ChatFrame" .. i .. "EditBox"]
            if edit then
                local original = edit:GetScript("OnEnterPressed")
                edit:SetScript("OnEnterPressed", function(self, ...)
                    local text = self:GetText()
                    if enabled and text and text:sub(1,1) ~= "/" and text:find("[\208\209]") then
                        if enqueue("!OUT\t" .. text) then
                            lastDraft, lastEdit, lastWasWim = text, self, false
                            self:SetText("")
                            self:Hide()
                        else
                            notice("Очередь заполнена или текст слишком длинный. Черновик оставлен в чате.")
                        end
                        return
                    end
                    if original then original(self, ...) end
                end)
            end
        end
        return
    end
    if event == "PLAYER_REGEN_ENABLED" then
        SetOverrideBinding(frame, true, "F8", "FOREVEROVERLAY_TOGGLE")
        frame:UnregisterEvent("PLAYER_REGEN_ENABLED")
        return
    end
    if not enabled then return end
    if secret(message) or secret(sender) then return end
    if type(message) ~= "string" or type(sender) ~= "string" then return end
    if not message:find("[A-Za-z]") or message:find("[\208\209]") then return end
    if Ambiguate(sender, "none") == UnitName("player") then return end
    local channel = event:sub(10)
    if channel == "PARTY_LEADER" then channel = "PARTY" end
    local class = ForeverTranslatorSenderClass(sender, select(10, ...))
    local data = channel .. "|" .. class .. "|" .. sender .. "\t" .. message
    enqueue(data)
end)
function ForeverOverlayToggle()
    enabled = not enabled
    notice(enabled and "Автоперевод включён." or "Автоперевод выключен.")
end
SLASH_FOREVEROVERLAYTOGGLE1 = "/fttoggle"
SlashCmdList.FOREVEROVERLAYTOGGLE = ForeverOverlayToggle
SLASH_FOREVEROVERLAYDRAFT1 = "/ftdraft"
SlashCmdList.FOREVEROVERLAYDRAFT = function()
    if not lastDraft or not lastEdit then notice("Черновика нет.") return end
    if lastWasWim then lastEdit:Show(); lastEdit:SetFocus()
    else ChatEdit_ActivateChat(lastEdit) end
    lastEdit:SetText(lastDraft)
end
frame:SetScript("OnUpdate", function(_, dt)
    attachWim()
    elapsed = elapsed + dt
    if elapsed >= 0.5 then elapsed = 0; nextFrame() end
end)
