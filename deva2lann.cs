using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace VRI.CSCD.Conversion
{
    class Deva2Lanna
    {
        static void Main(string[] args)
        {
            try
            {
                if (args.Length < 2 || args.Length > 3)
                {
                    PrintUsage();
                    return;
                }

                // validate args
                FileInfo fi = new FileInfo(args[0]);
                if (fi.Exists == false)
                {
                    Console.WriteLine("Input file does not exist");
                    return;
                }

                DirectoryInfo di = new DirectoryInfo(args[1]);
                if (di.Exists == false)
                {
                    Console.Write("Output directory does not exist. Would you like to create it?[y/n] ");
                    if (Console.ReadLine().ToLower().Substring(0, 1) == "y")
                    {
                        di.Create();
                    }
                    else
                    {
                        return;
                    }
                }

                Deva2Lanna d2t = new Deva2Lanna();
                d2t.InputFilePath = args[0];
                d2t.OutputFilePath = di.FullName + "\\" + fi.Name;
                d2t.Convert();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex);
            }
        }

        static void PrintUsage()
        {
            Console.WriteLine("Transliterates Unicode Devanagari to Unicode Tai Tham (Lanna) script");
            Console.WriteLine("syntax:");
            Console.WriteLine("deva2lanna input [output]");
        }
        // end static methods


        private Hashtable deva2Lanna;

        public Deva2Lanna()
        {
            deva2Lanna = new Hashtable();

            /* * Tai Tham (Lanna) Unicode Range: U+1A20 to U+1AAF 
             * Mapping based on standard Pali usage in Lanna script
             */

            // velar stops (Vagga Ka)
            deva2Lanna['\x0915'] = '\x1A20'; // High Ka
            deva2Lanna['\x0916'] = '\x1A21'; // High Kha
            deva2Lanna['\x0917'] = '\x1A23'; // Low Ka (used for Ga)
            deva2Lanna['\x0918'] = '\x1A24'; // Low Kha (used for Gha)
            deva2Lanna['\x0919'] = '\x1A26'; // Nga
            
            // palatal stops (Vagga Ca)
            deva2Lanna['\x091A'] = '\x1A27'; // High Ca
            deva2Lanna['\x091B'] = '\x1A28'; // High Cha
            deva2Lanna['\x091C'] = '\x1A2A'; // Low Ca (used for Ja)
            deva2Lanna['\x091D'] = '\x1A2B'; // Low Cha (used for Jha)
            deva2Lanna['\x091E'] = '\x1A2D'; // High Nya (Standard for Pali Initial)

            // retroflex stops (Vagga Ta - Patak)
            deva2Lanna['\x091F'] = '\x1A2E'; // Rata
            deva2Lanna['\x0920'] = '\x1A2F'; // High Ratha
            deva2Lanna['\x0921'] = '\x1A30'; // Da
            deva2Lanna['\x0922'] = '\x1A31'; // Low Ratha
            deva2Lanna['\x0923'] = '\x1A32'; // Na

            // dental stops (Vagga Ta)
            deva2Lanna['\x0924'] = '\x1A33'; // High Ta
            deva2Lanna['\x0925'] = '\x1A34'; // High Tha
            deva2Lanna['\x0926'] = '\x1A35'; // Low Ta (used for Da)
            deva2Lanna['\x0927'] = '\x1A36'; // Low Tha (used for Dha)
            deva2Lanna['\x0928'] = '\x1A37'; // Na

            // labial stops (Vagga Pa)
            deva2Lanna['\x092A'] = '\x1A38'; // High Pa
            deva2Lanna['\x092B'] = '\x1A39'; // High Pha
            deva2Lanna['\x092C'] = '\x1A3A'; // Low Pa (used for Ba)
            deva2Lanna['\x092D'] = '\x1A3B'; // Low Pha (used for Bha)
            deva2Lanna['\x092E'] = '\x1A3C'; // Ma

            // liquids, fricatives, etc.
            deva2Lanna['\x092F'] = '\x1A3D'; // Low Ya
            deva2Lanna['\x0930'] = '\x1A3F'; // High Ra
            deva2Lanna['\x0932'] = '\x1A40'; // High La
            deva2Lanna['\x0935'] = '\x1A41'; // Wa (Va)
            deva2Lanna['\x0938'] = '\x1A42'; // High Sa
            deva2Lanna['\x0939'] = '\x1A44'; // High Ha
            deva2Lanna['\x0933'] = '\x1A45'; // La (Lla)

            // independent vowels
            // Note: Pali Lanna typically uses High A (1A22) as a vowel holder or specific Independent signs
            deva2Lanna['\x0905'] = '\x1A22'; // High A (acting as A)
            deva2Lanna['\x0906'] = "\x1A22\x1A63"; // High A + Mai Ka = Aa
            deva2Lanna['\x0907'] = '\x1A4E'; // Independent I
            deva2Lanna['\x0908'] = '\x1A4F'; // Independent II
            deva2Lanna['\x0909'] = '\x1A50'; // Independent U
            deva2Lanna['\x090A'] = '\x1A51'; // Independent UU
            deva2Lanna['\x090F'] = '\x1A52'; // Independent E (Note: Usage varies, sometimes 1A22+1A6E)
            deva2Lanna['\x0913'] = '\x1A53'; // Independent O

            // dependent vowel signs
            deva2Lanna['\x093E'] = '\x1A63'; // Mai Ka (aa)
            deva2Lanna['\x093F'] = '\x1A65'; // I
            deva2Lanna['\x0940'] = '\x1A66'; // II
            deva2Lanna['\x0941'] = '\x1A69'; // U
            deva2Lanna['\x0942'] = '\x1A6A'; // UU
            deva2Lanna['\x0947'] = '\x1A6E'; // E (Mai Ke)
            deva2Lanna['\x094B'] = "\x1A6E\x1A63"; // O (Mai Ke + Mai Ka) - Logical order in Unicode

            // numerals (Using Tai Tham Hora Digits usually for Pali)
            deva2Lanna['\x0966'] = '\x1A80';
            deva2Lanna['\x0967'] = '\x1A81';
            deva2Lanna['\x0968'] = '\x1A82';
            deva2Lanna['\x0969'] = '\x1A83';
            deva2Lanna['\x096A'] = '\x1A84';
            deva2Lanna['\x096B'] = '\x1A85';
            deva2Lanna['\x096C'] = '\x1A86';
            deva2Lanna['\x096D'] = '\x1A87';
            deva2Lanna['\x096E'] = '\x1A88';
            deva2Lanna['\x096F'] = '\x1A89';

            // other
            deva2Lanna['\x0902'] = '\x1A76'; // Mai Kang (Niggahita/Anusvara)
            deva2Lanna['\x094D'] = '\x1A60'; // Sakot (Virama/Killer) - Essential for stacking
            
            // Punctuation
            // Devanagari abbreviation sign -> Lanna has no direct single char equivalent often used, 
            // but we might leave it as period or handle in peyyala logic.
            deva2Lanna['\x0970'] = '.'; 
            deva2Lanna['\x200C'] = ""; // ZWNJ (ignore)
            deva2Lanna['\x200D'] = ""; // ZWJ (ignore)
        }

        public string InputFilePath
        {
            get { return inputFilePath; }
            set { inputFilePath = value; }
        }
        private string inputFilePath;

        public string OutputFilePath
        {
            get { return outputFilePath; }
            set { outputFilePath = value; }
        }
        private string outputFilePath;


        public void Convert()
        {
            StreamReader sr = new StreamReader(InputFilePath);
            string devStr = sr.ReadToEnd();
            sr.Close();

            // change name of stylesheet for Lanna/Tai Tham
            devStr = devStr.Replace("tipitaka-deva.xsl", "tipitaka-lanna.xsl");

            // convert to Lanna style of peyyala: Double Angkhan + pe + Double Angkhan
            // Using 1AA9 (Angkhankhu) for double danda equivalent
            devStr = devStr.Replace("\x2026\x092A\x094B\x0970\x2026", "\x1AA9\x1A38\x1A6E\x1AA9");

            string str = Convert(devStr);

            str = ConvertDandas(str);
            str = CleanupPunctuation(str);

            StreamWriter sw = new StreamWriter(OutputFilePath, false, Encoding.Unicode);
            sw.Write(str);
            sw.Flush();
            sw.Close();
        }

        // more generalized, reusable conversion method
        public string Convert(string devStr)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in devStr.ToCharArray())
            {
                if (deva2Lanna.ContainsKey(c))
                    sb.Append(deva2Lanna[c]);
                else
                    sb.Append(c);
            }

            string lanna = sb.ToString();

            // --- Contextual Adjustments for Tai Tham ---

            // Handle Nya + Sakot + Nya -> Nya (subjoined form is implicit in font or specific char)
            // In Lanna Pali, double Nya is often written as High Nya + Subjoined High Nya.
            // But sometimes a special ligature is used. Standard Sakot behavior usually suffices for fonts.
            
            // Medials Handling (Ra, Ya, La, Wa after Sakot)
            // Replace Sakot (1A60) + Ya (1A3D) with Medial Ya (Pah - 1A55)
            lanna = lanna.Replace("\x1A60\x1A3D", "\x1A55");

            // Replace Sakot (1A60) + Ra (1A3F) with Medial Ra (Ra Haang - 1A56)
            // Note: In Pali, "Krya" implies K + Sakot + R + Ya. 
            // If it is Kra, it is K + Sakot + R. 
            lanna = lanna.Replace("\x1A60\x1A3F", "\x1A56");

            // Replace Sakot (1A60) + La (1A40) with Medial La (1A57)
            lanna = lanna.Replace("\x1A60\x1A40", "\x1A57");

            // Replace Sakot (1A60) + Wa (1A41) -> Wa acts as subscript automatically in fonts with Sakot,
            // but strictly, it's just Subscript Wa. There isn't a separate codepoint for Medial Wa 
            // distinct from Subscript Wa in the same way as Pah/Ra Haang. 
            // We leave Sakot + Wa as is, fonts render it as subscript Wa.

            // Handle "Tall AA" (Mai Ka Tang Lai - 1A64)
            // Lanna often uses Tall AA for aesthetics when the consonant is rounded or has a tail 
            // (like Ka, Tha, Wa).
            
            // after High Ka (1A20)
            lanna = lanna.Replace("\x1A20\x1A63", "\x1A20\x1A64"); // Ka + Aa -> Ka + Tall Aa
            
            // after Low Ka/Ga (1A23)
            lanna = lanna.Replace("\x1A23\x1A63", "\x1A23\x1A64"); 
            
            // after High Tha (1A34)
            lanna = lanna.Replace("\x1A34\x1A63", "\x1A34\x1A64");

            // after Wa (1A41)
            lanna = lanna.Replace("\x1A41\x1A63", "\x1A41\x1A64");

            // Also handle the 'O' vowel (Mai Ke + Mai Ka) for these consonants to use Tall AA
            // O is 1A6E (Ke) + [Consonant] + 1A63 (Ka).
            // But since our mapping puts Vowels after consonants logically: [Consonant] + 1A6E + 1A63
            // Wait, Unicode Logical Order: Consonant + Vowel Signs.
            // Mai Ke (Pre-base) is stored AFTER consonant in logical order but rendered before.
            // Mapping: O = 1A6E + 1A63.
            
            // Correct Tall AA in O vowel context:
            // Ka + Ke + Ka -> Ka + Ke + Tall Ka
            lanna = lanna.Replace("\x1A20\x1A6E\x1A63", "\x1A20\x1A6E\x1A64");
            lanna = lanna.Replace("\x1A23\x1A6E\x1A63", "\x1A23\x1A6E\x1A64");
            lanna = lanna.Replace("\x1A34\x1A6E\x1A63", "\x1A34\x1A6E\x1A64");
            lanna = lanna.Replace("\x1A41\x1A6E\x1A63", "\x1A41\x1A6E\x1A64");

            // Fix Great Sa (Ssa) - In Lanna, Ssa is High Sa + Sakot + High Sa
            // The mapping `\x0938\x094D\x0938` becomes `1A42\x1A60\x1A42`.
            // There is a specific ligature `High Ssa` (1A43) mainly used in Northern Thai,
            // but Pali often uses the stacked form. If we want 1A43:
            // lanna = lanna.Replace("\x1A42\x1A60\x1A42", "\x1A43"); 
            // Keeping standard stacking for safety unless 1A43 is preferred for Pali.

            return lanna;
        }

        public string ConvertDandas(string str)
        {
            // in gathas, single dandas convert to Angkhan (1AA8), double to Angkhankhu (1AA9)
            str = Regex.Replace(str, "<p rend=\"gatha[a-z0-9]*\">.+?</p>",
                new MatchEvaluator(this.ConvertGathaDandas));

            // convert all others to Angkhankhu (Double Line equivalent in function)
            str = str.Replace("\x0964", "\x1AA9"); // Danda -> Angkhankhu (often used as terminator)
            str = str.Replace("\x0965", "\x1AA9"); // Double Danda -> Angkhankhu

            // convert commas to Angkhan (Single) or keep comma? 
            // Traditional Lanna uses Angkhan (1AA8) for pauses.
            str = str.Replace(",", "\x1AA8");

            // convert ellipsis to Angkhankhu
            str = str.Replace("\x2026", "\x1AA9");

            return str;
        }

        public string ConvertGathaDandas(Match m)
        {
            string str = m.Value;
            str = str.Replace(",", "\x1AA8"); // comma -> Angkhan
            str = str.Replace("\x0964", "\x1AA8"); // danda -> Angkhan (Single)
            str = str.Replace("\x0965", "\x1AA9"); // double danda -> Angkhankhu (Double)
            return str;
        }

        public string CleanupPunctuation(string str)
        {
            str = str.Replace(" ,", ",");
            str = str.Replace(" ?", "?");
            str = str.Replace(" !", "!");
            str = str.Replace(" ;", ";");
            str = str.Replace(" .", ".");
            return str;
        }
    }
}