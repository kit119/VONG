using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace CST.Conversion
{
    class Deva2Viet
    {
        static void Main(string[] args)
        {
            try
            {
                if (args.Length < 2)
                {
                    Console.WriteLine("Usage: deva2viet <input_file> <output_dir>");
                    return;
                }

                FileInfo fi = new FileInfo(args[0]);
                DirectoryInfo di = new DirectoryInfo(args[1]);
                if (!di.Exists) di.Create();

                Deva2Viet d2v = new Deva2Viet();
                d2v.InputFilePath = args[0];
                d2v.OutputFilePath = Path.Combine(di.FullName, fi.Name);
                
                d2v.ConvertFile();
                Console.WriteLine("Transliteration to Vietnamese Complete: " + d2v.OutputFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private Hashtable deva2Viet;

        public Deva2Viet()
        {
            deva2Viet = new Hashtable();

            // === VOWELS (Mhayana Vietnamese Style) ===
            deva2Viet['\x0905'] = "a";    
            deva2Viet['\x0906'] = "a";    // บาลีเวียดนามมักไม่ใช้เครื่องหมายลากเสียงยาวในบทสวดทั่วไป
            deva2Viet['\x0907'] = "i";    
            deva2Viet['\x0908'] = "i";    
            deva2Viet['\x0909'] = "u";    
            deva2Viet['\x090A'] = "u";    
            deva2Viet['\x090F'] = "ê";    // e ในบาลีออกเสียงเอ ตรงกับ ê ในเวียดนาม
            deva2Viet['\x0913'] = "ô";    // o ในบาลีออกเสียงโอ ตรงกับ ô ในเวียดนาม

            // === CONSONANTS ===
            deva2Viet['\x0915'] = "k";    
            deva2Viet['\x0916'] = "kh";   
            deva2Viet['\x0917'] = "g";    
            deva2Viet['\x0918'] = "gh";   
            deva2Viet['\x0919'] = "ng";   // ง
            
            deva2Viet['\x091A'] = "ch";   // จ -> ch แบบเวียดนาม
            deva2Viet['\x091B'] = "chh";  
            deva2Viet['\x091C'] = "j";    
            deva2Viet['\x091D'] = "jh";   
            deva2Viet['\x091E'] = "nh";   // ญ -> nh แบบเวียดนาม

            deva2Viet['\x091F'] = "t";    
            deva2Viet['\x0920'] = "th";   
            deva2Viet['\x0921'] = "d";    
            deva2Viet['\x0922'] = "dh";   
            deva2Viet['\x0923'] = "n";    

            deva2Viet['\x0924'] = "t";    
            deva2Viet['\x0925'] = "th";   
            deva2Viet['\x0926'] = "đ";    // ท/ด ในเวียดนามใช้ đ เพื่อออกเสียง d
            deva2Viet['\x0927'] = "đh";   
            deva2Viet['\x0928'] = "n";    

            deva2Viet['\x092A'] = "p";    
            deva2Viet['\x092B'] = "ph";   
            deva2Viet['\x092C'] = "b";    
            deva2Viet['\x092D'] = "bh";   
            deva2Viet['\x092E'] = "m";    

            deva2Viet['\x092F'] = "y";    
            deva2Viet['\x0930'] = "r";    
            deva2Viet['\x0932'] = "l";    
            deva2Viet['\x0935'] = "v";    
            deva2Viet['\x0938'] = "s";    
            deva2Viet['\x0939'] = "h";    

            // Dependent Vowels
            deva2Viet['\x093E'] = "a";    
            deva2Viet['\x093F'] = "i";    
            deva2Viet['\x0940'] = "i";    
            deva2Viet['\x0941'] = "u";    
            deva2Viet['\x0942'] = "u";    
            deva2Viet['\x0947'] = "ê";    
            deva2Viet['\x094B'] = "ô";    
            deva2Viet['\x094D'] = "";     // virama

            // Special
            deva2Viet['\x0902'] = "m";    // Anusvara/Niggahita ในเวียดนามมักออกเสียง ม
            deva2Viet['a'] = "a";         // Inherent vowel
        }

        public string InputFilePath { get; set; }
        public string OutputFilePath { get; set; }

        public void ConvertFile()
        {
            string content = File.ReadAllText(InputFilePath, Encoding.UTF8);

            // ป้องกันชื่อ Stylesheet
            content = content.Replace("tipitaka-deva.xsl", "tipitaka-viet.xsl");

            // แยก Tag ออกเพื่อไม่ให้โดนแปลง
            string processed = Regex.Replace(content, "(<[^>]+>)|([^<]+)", m =>
            {
                if (m.Groups[1].Success) return m.Groups[1].Value;
                return ConvertContent(m.Groups[2].Value);
            });

            File.WriteAllText(OutputFilePath, processed, Encoding.UTF8);
        }

        private string ConvertContent(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            // เติมสระ 'a' หลังพยัญชนะเดี่ยว
            text = Regex.Replace(text, "([\x0915-\x0939])([^\x093E-\x094Da])", "$1a$2");
            text = Regex.Replace(text, "([\x0915-\x0939])([^\x093E-\x094Da])", "$1a$2");

            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (deva2Viet.ContainsKey(c))
                    sb.Append(deva2Viet[c]);
                else
                    sb.Append(c);
            }

            string result = sb.ToString();
            
            // ปรับแต่งการสะกดแบบเวียดนาม (Optional cleanup)
            result = result.Replace("aa", "a"); // บาลีมหายานเวียดนามไม่นิยมเบิ้ลตัวอักษร
            result = result.Replace("\x0964", "."); // Danda
            result = result.Replace("\x0965", "."); 

            return result;
        }
    }
}