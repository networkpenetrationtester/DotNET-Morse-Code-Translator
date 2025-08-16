using System;

class Translator
{
    enum Beeps
    {
        BEEP_SHORT,
        BEEP_LONG,
        SIL_SHORT,
        SIL_LONG
    }

    static readonly Dictionary<char, Beeps> BeepCommands = new Dictionary<char, Beeps>()
        {
            {' ', Beeps.SIL_SHORT},
            {'/', Beeps.SIL_LONG},
            {'.', Beeps.BEEP_SHORT},
            {'-', Beeps.BEEP_LONG}
        };

    static readonly Dictionary<String, String> CONVERTER = new Dictionary<String, String>()
        {
            {".-",      "A"},
            {"-...",    "B"},
            {"-.-.",    "C"},
            {"-..",     "D"},
            {".",       "E"},
            {"..-.",    "F"},
            {"--.",     "G"},
            {"....",    "H"},
            {"..",      "I"},
            {".---",    "J"},
            {"-.-",     "K"},
            {".-..",    "L"},
            {"--",      "M"},
            {"-.",      "N"},
            {"---",     "O"},
            {".--.",    "P"},
            {"--.-",    "Q"},
            {".-.",     "R"},
            {"...",     "S"},
            {"-",       "T"},
            {"..-",     "U"},
            {"...-",    "V"},
            {".--",     "W"},
            {"-..-",    "X"},
            {"-.--",    "Y"},
            {"--..",    "Z"},
            {"/",       " "},
            {"A",       ".-"},
            {"B",       "-..."},
            {"C",       "-.-."},
            {"D",       "-.."},
            {"E",       "."},
            {"F",       "..-."},
            {"G",       "--."},
            {"H",       "...."},
            {"I",       ".."},
            {"J",       ".---"},
            {"K",       "-.-"},
            {"L",       ".-.."},
            {"M",       "--"},
            {"N",       "-."},
            {"O",       "---"},
            {"P",       ".--."},
            {"Q",       "--.-"},
            {"R",       ".-."},
            {"S",       "..."},
            {"T",       "-"},
            {"U",       "..-"},
            {"V",       "...-"},
            {"W",       ".--"},
            {"X",       "-..-"},
            {"Y",       "-.--"},
            {"Z",       "--.."},
            {" ",       "/"}
        };

    public static String ToMorse(string ascii)
    {
        string morse = "";
        for (int i = 0; i < ascii.Length; i++)
        {
            string c = CONVERTER[ascii[i].ToString().ToUpper()];
            morse += c;
            Beep(c);
            if (i + 1 < ascii.Length) morse += ' ';
        }
        return morse;
    }

    public static void Beep(string morse)
    {
        for (int i = 0; i < morse.Length; i++)
        {
            char c = morse[i];
            switch (BeepCommands[c])
            {
                case Beeps.BEEP_SHORT:
                    Console.Beep(800, 100);
                    break;
                case Beeps.BEEP_LONG:
                    Console.Beep(800, 200);
                    break;
                case Beeps.SIL_SHORT:
                    Thread.Sleep(100);
                    break;
                case Beeps.SIL_LONG:
                    Thread.Sleep(200);
                    break;
            }

        }
    }

    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Enter ASCII to convert into Morse Code: ");
            string? input = Console.ReadLine();
            if (null != input)
                Console.WriteLine(ToMorse(input));
        }
    }
}
