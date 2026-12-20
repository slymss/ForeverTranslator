using System;
using System.Drawing;
using System.Collections.Generic;
partial class Translator {
    static readonly Dictionary<string,int> classColors=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase) {
        {"WARRIOR",0xC79C6E},{"PALADIN",0xF58CBA},{"HUNTER",0xABD473},
        {"ROGUE",0xFFF569},{"PRIEST",0xFFFFFF},{"DEATHKNIGHT",0xC41F3B},
        {"SHAMAN",0x0070DE},{"MAGE",0x69CCF0},{"WARLOCK",0x9482C9},
        {"DRUID",0xFF7D0A},{"MONK",0x00FF96},{"DEMONHUNTER",0xA330C9},{"EVOKER",0x33937F}
    };
    static Color ClassColor(string name) {
        int rgb;
        if(name!=null && classColors.TryGetValue(name,out rgb)) return Color.FromArgb((rgb>>16)&255,(rgb>>8)&255,rgb&255);
        return Color.White;
    }
}
