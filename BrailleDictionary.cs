using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpresoraBraille;

public class BrailleDictionary
{
    public static Dictionary<char, int[]> BrailleChars { get; }

    static BrailleDictionary()
    {
        BrailleChars = new Dictionary<char, int[]>
        {
            {'a', new int[] {1, 0, 0, 0, 0, 0}},
            {'b', new int[] {1, 0, 1, 0, 0, 0}},
            {'c', new int[] {1, 1, 0, 0, 0, 0}},
            {'d', new int[] {1, 1, 0, 1, 0, 0}},
            {'e', new int[] {1, 0, 0, 1, 0, 0}},
            {'f', new int[] {1, 1, 1, 0, 0, 0}},
            {'g', new int[] {1, 1, 1, 1, 0, 0}},
            {'h', new int[] {1, 0, 1, 1, 0, 0}},
            {'i', new int[] {0, 1, 1, 0, 0, 0}},
            {'j', new int[] {0, 1, 1, 1, 0, 0}},
            {'k', new int[] {1, 0, 0, 0, 1, 0}},
            {'l', new int[] {1, 0, 1, 0, 1, 0}},
            {'m', new int[] {1, 1, 0, 0, 1, 0}},
            {'n', new int[] {1, 1, 0, 1, 1, 0}},
            {'o', new int[] {1, 0, 0, 1, 1, 0}},
            {'p', new int[] {1, 1, 1, 0, 1, 0}},
            {'q', new int[] {1, 1, 1, 1, 1, 0}},
            {'r', new int[] {1, 0, 1, 1, 1, 0}},
            {'s', new int[] {0, 1, 1, 0, 1, 0}},
            {'t', new int[] {0, 1, 1, 1, 1, 0}},
            {'u', new int[] {1, 0, 0, 0, 1, 1}},
            {'v', new int[] {1, 0, 1, 0, 1, 1}},
            {'w', new int[] {0, 1, 1, 1, 0, 1}},
            {'x', new int[] {1, 1, 0, 0, 1, 1}},
            {'y', new int[] {1, 1, 0, 1, 1, 1}},
            {'z', new int[] {1, 0, 0, 1, 1, 1}},
            {'0', new int[] {0, 1, 1, 1, 0, 0}},
            {'1', new int[] {1, 0, 0, 0, 0, 0}},
            {'2', new int[] {1, 0, 1, 0, 0, 0}},
            {'3', new int[] {1, 1, 0, 0, 0, 0}},
            {'4', new int[] {1, 1, 0, 1, 0, 0}},
            {'5', new int[] {1, 0, 0, 1, 0, 0}},
            {'6', new int[] {1, 1, 1, 0, 0, 0}},
            {'7', new int[] {1, 1, 1, 1, 0, 0}},
            {'8', new int[] {1, 0, 1, 1, 0, 0}},
            {'9', new int[] {0, 1, 1, 0, 0, 0}},
            {'.', new int[] {0, 0, 1, 1, 0, 1}},  // Punto decimal
            {',', new int[] {0, 0, 1, 0, 0, 1}},  // Coma
            {'?', new int[] {0, 1, 0, 1, 1, 0}},  // Signo de interrogación
            {'!', new int[] {0, 1, 1, 0, 1, 1}},  // Signo de exclamación
            {'@', new int[] {0, 1, 1, 1, 0, 1}},  // Símbolo de arroba
            {'&', new int[] {0, 1, 0, 0, 1, 0}},  // Ampersand
            {'+', new int[] {0, 1, 0, 1, 0, 1}},  // Signo de suma
            {'-', new int[] {0, 1, 0, 0, 0, 1}},  // Signo de resta
            {'*', new int[] {0, 1, 0, 1, 1, 1}},  // Asterisco
            {'/', new int[] {0, 1, 0, 1, 0, 0}},  // Barra inclinada
            {'=', new int[] {0, 1, 0, 0, 1, 1}},  // Signo de igual
            {' ', new int[] {0, 0, 0, 0, 0, 0}},
        };
    }
}
