using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Translator {
    static class SlangNouns {
        const string Rows=@"dispel~диспел|диспель|диспелл~рассеивание
purge~пурж~рассеивание положительного эффекта
cleanse~клинс~очищение
curse~курса|кёрс|керс~проклятие
poison~пойзон~яд
magic effect~магический эффект~магический эффект
debuff~дебаф|дебафф~дебаф
buff~баф|бафф~баф
crowd control~контроль|цц~контроль
Polymorph~полиморф|овца|овечка|шип~полиморф
Fear~фир|фирок~страх
Sap~сап~ошеломление
Stun~стан~оглушение
Root~рут~обездвиживание
Silence~сайленс|сало~немота
Snare~снэр|снер~замедление
interrupt~интеррапт|кик~прерывание
cooldown~кд|кулдаун|кдшка~время восстановления
global cooldown~гкд~глобальное время восстановления
threat~трит|тхрет~угроза
aggro~агро|аггро~агро
taunt~таунт~провокация
pull~пулл|пул|пуло~пулл
wipe~вайп~вайп
add~адд|аддс~дополнительный моб
mob~моб|моба~моб
pack~пак|пачка~пак мобов
trash mobs~треш|трэш|трешмобы~обычные мобы
patrol~патруль|патрулька~патруль
respawn~респ|респавн~возрождение
boss~босс~босс
raid~рейд~рейд
dungeon~данж|данжик|инст|инстанс~подземелье
lockout~локаут|сейв~сохранение подземелья
reset~ресет|сброс~сброс
line of sight~лос|лосс~прямая видимость
out of range~вне ренжа|вне ренджа~вне радиуса
range~ренж|рендж~радиус действия
melee~мили|мелишник~ближний бой
ranged~ренджед|рдд~дальний бой
damage dealer~дд~наноситель урона
healer~хил|хилер~лекарь
tank~танк~танк
off-tank~оффтанк|от~второй танк
main tank~мт~основной танк
aggro reset~сброс агро~сброс угрозы
damage over time~дот|дотка~урон со временем
healing over time~хот|хотка~лечение со временем
area of effect~аое|аоешка~область действия
single target~сингл таргет|ст~одна цель
cleave~клив~урон по нескольким целям
burst~бурст~мощный короткий урон
proc~прок~срабатывание эффекта
critical strike~крит|кританула~критический удар
haste~хаст~скорость
hit rating~меткость~меткость
armor penetration~арп~пробивание брони
spell power~спд|спеллпауэр~сила заклинаний
attack power~ап|атакпауэр~сила атаки
resilience~ресил|резил~устойчивость
mana regeneration~манареген|реген маны~восстановление маны
health regeneration~реген хп~восстановление здоровья
health~хп|хелс~здоровье
mana~мана~мана
out of mana~оом|уом~нет маны
low on mana~лоу мана|мало маны~мало маны
low health~лоу хп|лоухп~мало здоровья
Bloodlust~бл|бладласт~бладласт
Heroism~героизм|хиро~героизм
trinket~триня|тринки|тринкет~аксессуар
potion~потка|пот~зелье
flask~фласка|фласк~настой
food buff~баф еды~бонус от еды
consumables~консумы|консумки~расходники
enchant~энчант|чарка~чары
socket~сокет|дырка~гнездо
gem~гем|камень~самоцвет
gear~гир|шмот|шмотки~экипировка
gear score~гирскор|гс~уровень экипировки
best in slot~бис~лучший предмет для слота
main spec~мейнспек|мс~основная специализация
off spec~оффспек|ос~дополнительная специализация
specialization~спек|спека~специализация
respec~респек~смена специализации
loot~лут~добыча
loot roll~лутролл|ролл~бросок на добычу
bind on pickup~боп~персональный при получении
bind on equip~боэ~персональный при надевании
best in slot gear~бис шмот~лучшая экипировка
auction house~ах|аук~аукцион
materials~маты|материалы~материалы
profession~профа~профессия
craft~крафт~изготовление
reagents~реаги|реагенты~реагенты
summoning stone~камень призыва~камень призыва
summon~саммон|суммон~призыв
portal~портал~портал
teleport~тп|телепорт~телепортация
Hearthstone~хс|хартстоун~камень возвращения
group~группа|пати~группа
raid leader~рл~лидер рейда
party leader~пл~лидер группы
pick-up group~пуг|паг~случайная группа
looking for group~лфг~ищу группу
looking for more~лфм~ищем игроков
invitation~инвайт|инва~приглашение
ready check~реади чек~проверка готовности
raid marker~метка рейда|рм~метка рейда
skull~черепок~череп
mechanic~механика~механика
phase~фаза~фаза
enrage~энрейдж|энрейж~ярость босса
strategy~страт|тактика~тактика
hard mode~хардмод|хм~сложный режим
heroic~хер~героический режим
normal mode~нормал~обычный режим
battleground~бг~поле боя
arena~арена~арена
flag carrier~флагоносец|фк~носитель флага
graveyard~гейв|гв~кладбище
capture~кап~захват
defend~деф~защита
incoming~инк|инкам~приближаются
gank~ганк~нападение на игрока
camping~кемп|кемпинг~караулить на месте
kiting~кайт~кайт
lag~лаги|лаг~задержка
disconnect~дисконнект|дц~разрыв соединения
ping~пинг~задержка
away from keyboard~афк~отошёл
be right back~брб~скоро вернусь
in my opinion~имхо~по моему мнению
I don't know~хз~не знаю
my mistake~мб|мой фейл~моя ошибка
thanks~спс|пасиб~спасибо
please~пж|плиз|пжлст~пожалуйста
let's go~го|погнали~погнали
well played~вп~хорошо сыграно
good game~гг~хорошая игра";
        static readonly Dictionary<string,string> Ru=Build(false);
        static readonly Dictionary<string,string> En=Build(true);
        static Dictionary<string,string> Build(bool english) {
            var d=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach(string row in Rows.Split('\n')) {
                string[] f=row.Trim().Split('~');
                if(f.Length!=3) continue;
                if(english) {
                    if(!d.ContainsKey(f[0])) d.Add(f[0],f[2]);
                } else foreach(string alias in f[1].Split('|')) {
                    if(!d.ContainsKey(alias)) d.Add(alias,f[0]);
                }
            }
            return d;
        }
        internal static bool Translate(string text,string target,out string translated) {
            translated=null;
            string key=text.Trim().TrimEnd('.','!','?',',','…').Trim();
            string value;
            var map=target.StartsWith("EN",StringComparison.OrdinalIgnoreCase)?Ru:En;
            if(!map.TryGetValue(key,out value)) return false;
            string suffix=text.Trim().Substring(key.Length);
            translated=value+suffix; return true;
        }
        internal static void AddHints(string text,List<string> hints) {
            foreach(Match m in Regex.Matches(text,@"[\p{L}]+")) {
                string value;
                if(Ru.TryGetValue(m.Value,out value)) {
                    string hint=m.Value+" = "+value;
                    if(!hints.Contains(hint)) hints.Add(hint);
                }
                if(hints.Count>=6) break;
            }
        }
    }
}
