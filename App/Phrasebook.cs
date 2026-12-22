using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Translator {
    // Whole-message equivalents and advisory context for longer chat messages.
    static class PhraseData {
        internal static readonly Dictionary<string,string> RuToEn=new Dictionary<string,string>();
        internal static readonly Dictionary<string,string> EnToRu=new Dictionary<string,string>();
        internal static readonly List<KeyValuePair<string,string>> Hints=new List<KeyValuePair<string,string>>();
        const string Pairs=@"куда дать портал|куда кинуть портал|куда поставить портал|куда тебе портал|куда нужен портал|куда портал => Where do you want the portal to go? 
куда тебе нужен портал|куда вам нужен портал|куда вам портал => Where do you need a portal to?
сделать тебе портал|дать тебе портал => Do you want me to make you a portal?
кому нужен портал|кому дать портал => Who needs a portal?
открыть портал в штормград => Open a portal to Stormwind
дай портал в штормград|кинь портал в штормград => Can you portal me to Stormwind?
дай портал в стальгорн|кинь портал в стальгорн => Can you portal me to Ironforge?
дай портал в шаттрат|кинь портал в шаттрат => Can you portal me to Shattrath?
спасибо за портал|спс за портал => Thanks for the portal
где портал => Where is the portal?
портал уже открыт => The portal is already open
я открыл портал => I opened the portal
я открою портал => I'll open a portal
у меня нет реагентов на портал => I don't have any reagents for a portal
у меня нет руны для портала => I don't have a portal rune
призови меня|саммон меня => Summon me
можешь меня призвать|можешь меня саммонить => Can you summon me?
кто может призвать => Can someone summon me?
подтверди призыв => Accept the summon
я не могу принять призыв => I can't accept the summon
где камень призыва => Where is the summoning stone?
подойдите к камню призыва => Come to the summoning stone
я уже у входа => I'm already at the entrance
я у входа => I'm at the entrance
я иду к входу|я иду ко входу => I'm on my way to the entrance
я уже в подземелье => I'm already in the dungeon
заходите в подземелье => Enter the dungeon
выходите из подземелья => Leave the dungeon
кто-нибудь у входа => Is anyone at the entrance?
где вход в подземелье => Where is the dungeon entrance?
где вы все => Where is everyone?
где ты сейчас => Where are you right now?
я в пути|уже в пути => I'm on my way
я скоро буду => I'll be there soon
подожди меня|подождите меня => Wait for me
подожди секунду|подождите секунду => Wait a second
секунду пожалуйста => One second, please
я сейчас вернусь => I'll be right back
я отошел|я отошёл => I'm going AFK
я вернулся|я вернулась => I'm back
я скоро выйду => I'll be leaving soon
мне пора => I have to go
всем спасибо за группу|спасибо за группу => Thanks for the group
спасибо за рейд => Thanks for the raid
всем пока => Bye everyone
удачи всем => Good luck, everyone
приятной игры => Have fun
хорошая игра => Good game
всем молодцы => Well played, everyone
я случайно потянул => I accidentally pulled
я случайно сагрил => I accidentally pulled aggro
я держу агро => I have aggro
я потерял агро => I lost aggro
сними с меня агро => Taunt it off me
танк держи босса => Tank, keep the boss on you
подождите танка => Wait for the tank
танк еще не готов|танк ещё не готов => The tank isn't ready yet
не тяните пока => Don't pull yet
не пулите пока => Don't pull yet
можно тянуть => You can pull
можно пулить => You can pull
готов к пуллу => Ready to pull
я начинаю пулл => I'm pulling
следующий пак => Next pack
осторожно патруль => Watch out for the patrol
патруль идет|патруль идёт => Patrol incoming
к нам идут мобы => Mobs are coming toward us
мы заагрили лишних => We pulled extra mobs
слишком много мобов => Too many mobs
убейте аддов => Kill the adds
сначала адды => Adds first
убейте босса => Kill the boss
бейте босса => Focus the boss
бейте череп => Skull first
сначала череп => Skull first
смените цель => Switch targets
пометьте цель => Mark the target
поставь метку => Place a marker
не бейте овцу => Don't break sheep
не сбивайте контроль => Don't break crowd control
я законтролю моба => I'll crowd control the mob
кинь овцу => Sheep it
сними проклятие => Remove the curse
сними яд => Remove the poison
сними дебаф => Dispel the debuff
диспель меня => Dispel me
сбивайте каст => Interrupt the cast
сбей каст => Interrupt the cast
кто сбивает следующий каст => Who's interrupting the next cast?
мой кик в кд => My interrupt is on cooldown
у меня кик в кд => My interrupt is on cooldown
у меня мало маны => I'm low on mana
мало маны => Low on mana
у меня нет маны|нет маны => I'm out of mana
подождите пока я восстановлю ману|подождите пока я регеню ману => Wait while I regen mana
мне надо попить => I need to drink
мне надо поесть => I need to eat
я пью ману => I'm drinking for mana
подожди пока я попью => Wait while I drink
хил без маны => Healer is out of mana
хилу нужна мана => The healer needs mana
хиль меня => Heal me
дай хил => I need a heal
мне нужен хил => I need a heal
хиль танка => Heal the tank
я не могу тебя хилить => I can't heal you
я вне ренжа => I'm out of range
ты вне ренжа => You're out of range
нет лоса => No line of sight
я не вижу тебя => I can't see you
подойди ближе => Come closer
стой рядом со мной => Stay near me
не стой в луже => Don't stand in the puddle
выходите из войда => Move out of the void zone
отойдите от босса => Move away from the boss
ближе к боссу => Move closer to the boss
соберитесь вместе => Stack together
расходитесь => Spread out
стойте за боссом => Stand behind the boss
не стойте перед боссом => Don't stand in front of the boss
я беру босса => I'll tank the boss
меняем танков => Tank swap
сними босса с меня => Taunt the boss off me
используй бладласт => Use Bloodlust
бл на пулле => Bloodlust on pull
у меня кд => My ability is on cooldown
все кд в откате => All my cooldowns are down
я использую кд => I'm using my cooldowns
ждите кд => Wait for cooldowns
не жмите кд => Don't use your cooldowns
я умер|я умерла => I died
меня убили => I got killed
воскреси меня|ресни меня => Resurrect me
можешь меня воскресить => Can you resurrect me?
не ресай меня => Don't resurrect me
я бегу к телу => I'm running back to my corpse
я уже воскрес => I already resurrected
не вайпаемся => Don't wipe
вайп => Wipe
ресаемся у входа => Res at the entrance
сбросьте подземелье => Reset the dungeon
кто лидер группы => Who's the party leader?
передай мне лидера => Make me party leader
пригласи меня в группу => Invite me to the group
кинь инвайт => Invite me
возьми меня в группу => Can I join your group?
я уже в группе => I'm already in a group
я выхожу из группы => I'm leaving the group
поищите замену => Find a replacement
ищу группу => Looking for group
ищем танка => Looking for a tank
ищем хила => Looking for a healer
ищем дд => Looking for DPS
ищем еще одного => Looking for one more
ищем ещё одного => Looking for one more
нужен танк => Need a tank
нужен хил => Need a healer
нужны дд => Need DPS
можно с вами => Can I join you?
какой лутролл => What are the loot rules?
мне нужен этот предмет => I need this item
мне не нужен этот предмет => I don't need this item
можно мне этот предмет => Can I have this item?
я роллю на мейнспек => I'm rolling for my main spec
я роллю на оффспек => I'm rolling for my off spec
кто-нибудь может зачаровать => Can anyone enchant this?
есть кто с профессией => Does anyone have the profession?
продаю материалы => Selling materials
кто-нибудь продает => Is anyone selling?
кто-нибудь продаёт => Is anyone selling?
сколько стоит => How much does it cost?
дорого для меня => That's too expensive for me
договорились => Deal
спасибо за помощь|спс за помощь => Thanks for the help
не за что => You're welcome
без проблем => No problem
моя ошибка => My mistake
я не понял => I didn't understand
повтори пожалуйста => Please repeat that
что ты имеешь в виду => What do you mean?
я плохо знаю английский => My English isn't very good
я использую переводчик => I'm using a translator
я не говорю по английски => I don't speak English
напиши в личку => Whisper me
я написал тебе в личку => I whispered you
проверь личку => Check your whispers
кто свободен => Who's free?
кто хочет в подземелье => Who wants to run a dungeon?
кто идет в подземелье => Who's going to the dungeon?
меня ганкнули => I got ganked
на меня напали => I'm under attack
помогите у входа => Help at the entrance
враг в городе => Enemy in town
враги идут к нам => Enemies are coming toward us
защищайте базу => Defend the base
атакуйте базу => Attack the base
флаг у меня => I have the flag
несу флаг => I'm carrying the flag
убейте носителя флага => Kill the flag carrier
верните флаг => Return the flag
я держу точку => I'm defending the objective
захватывайте точку => Capture the objective
не оставляйте базу => Don't leave the base
враг кастует => The enemy is casting
враг хилится => The enemy is healing
дави хила => Pressure the healer
меня фокусят => They're focusing me
меня контролят => I'm crowd controlled
сними с меня контроль => Dispel the crowd control on me
я в стане => I'm stunned
я в страхе => I'm feared
я в сапе => I'm sapped
я в овце => I'm sheeped
я заморожен => I'm frozen
мои тринкеты в кд => My trinkets are on cooldown
у него нет тринкета => His trinket is down
я скоро умру => I'm about to die
отступаем => Fall back
не разбегайтесь => Stay together
стойте тут => Stay here
я перезайду => I'll relog
у меня лаги => I'm lagging
у меня высокий пинг => My latency is high
меня выкинуло => I got disconnected
я не вижу чат => I can't see chat
я застрял => I'm stuck
подожди загрузку => Wait for the loading screen
where do you need a portal to|where do you want the portal to go|where should the portal be placed => Куда тебе нужен портал?
where should i portal you|where do you want me to portal you => Куда тебя портнуть?
can you portal me to stormwind => Можешь дать мне портал в Штормград?
can you summon me => Можешь меня призвать?
accept the summon => Подтверди призыв
wait while i regen mana|wait while i recharge my mana => Подождите, пока я восстановлю ману
im low on mana|i'm low on mana => У меня мало маны
i'm out of mana|oom => У меня нет маны
don't pull yet => Не тяните пока
you can pull => Можно пулить
adds incoming => Сейчас придут адды
check your whispers => Проверь личку";
        static string Normalize(string s) {
            return Regex.Replace(s.ToLowerInvariant().Replace('ё','е'),@"[^\p{L}\p{N}']+"," ").Trim();
        }
        static PhraseData() {
            foreach(string line in Pairs.Split('\n')) {
                string[] parts=line.Trim().Split(new[]{" => "},StringSplitOptions.None);
                if(parts.Length!=2) continue;
                string value=parts[1].Trim().TrimEnd('?','!','.');
                bool english=Regex.IsMatch(parts[0],@"^[a-zA-Z]");
                foreach(string alias in parts[0].Split('|')) {
                    string key=Normalize(alias);
                    if(key.Length==0) continue;
                    var map=english?EnToRu:RuToEn;
                    if(!map.ContainsKey(key)) map.Add(key,parts[1].Trim());
                    if(key.Length>=8) Hints.Add(new KeyValuePair<string,string>(key,alias.Trim()+" = "+value));
                }
            }
            Hints.Sort((a,b)=>b.Key.Length.CompareTo(a.Key.Length));
        }
        internal static bool Translate(string text,string target,out string translated) {
            translated=null;
            string value;
            var map=target.StartsWith("EN",StringComparison.OrdinalIgnoreCase)?RuToEn:EnToRu;
            if(!map.TryGetValue(Normalize(text),out value)) return false;
            // Preserve explicit punctuation where the equivalent has none.
            string end=text.Trim().Length==0?"":text.Trim().Substring(text.Trim().Length-1);
            if(".!?,…".Contains(end) && !".!?".Contains(value.Substring(value.Length-1))) value+=end;
            translated=value; return true;
        }
        internal static List<string> Context(string text) {
            string normalized=" "+Normalize(text)+" ";
            var result=new List<string>();
            foreach(var hint in Hints) {
                if(normalized.Contains(" "+hint.Key+" ")) result.Add(hint.Value);
                if(result.Count>=3) break;
            }
            return result;
        }
    }
}
