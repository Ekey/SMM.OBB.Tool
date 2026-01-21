using System;
using System.IO;

namespace SMM.Unpacker
{
    class Program
    {
        private static String m_Title = "Sine Mora (Mobile) OBB Unpacker";

        static void Main(String[] args)
        {
            Console.Title = m_Title;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(m_Title);
            Console.WriteLine("(c) 2026 Ekey (h4x0r) / v{0}\n", Utils.iGetApplicationVersion());
            Console.ResetColor();

            if (args.Length != 1 && args.Length != 2)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("[Usage]");
                Console.WriteLine("    SMM.Unpacker <m_ObbFile> <m_Directory>\n");
                Console.WriteLine("    m_File - Source of OBB file");
                Console.WriteLine("    m_Directory - Destination directory (Optional)\n");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[Examples]");
                Console.WriteLine("    SMM.Unpacker E:\\Games\\SMM\\main.124.com.digitalreality.sinemora.obb");
                Console.WriteLine("    SMM.Unpacker E:\\Games\\SMM\\main.124.com.digitalreality.sinemora.obb D:\\Unpacked");
                Console.ResetColor();
                return;
            }

            String m_ObbFile = args[0];
            String m_Output = null;

            if (args.Length == 2)
            {
                m_Output = Utils.iCheckArgumentsPath(args[1]);
            }
            else
            {
                m_Output = Path.GetDirectoryName(args[0]) + @"\" + Path.GetFileNameWithoutExtension(args[0]) + @"\";
            }

            if (!File.Exists(m_ObbFile))
            {
                throw new Exception("[ERROR]: Input OBB file -> " + m_ObbFile + " <- does not exist!");
            }

            ObbUnpack.iDoIt(m_ObbFile, m_Output);
        }
    }
}
