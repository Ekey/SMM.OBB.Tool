using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMM.Unpacker
{
    class ObbUnpack
    {
        public static Byte[] iReadDecryptData(FileStream TObbStream, String m_FileName, Int32 dwDataSize = 0)
        {
            if (TObbStream.Length > 4)
            {
                UInt32 dwMagic = TObbStream.ReadUInt32();

                if (dwMagic == 0x73476365)
                {
                    UInt32 dwHash = ObbHash.iGetStringHash32(Path.GetFileName(m_FileName));

                    var lpBuffer = TObbStream.ReadBytes(8);
                    lpBuffer =  ObbCipher.iDecryptData(lpBuffer, 8, dwHash, 0);

                    Int32 dwCompressedSize = BitConverter.ToInt32(lpBuffer, 0);
                    Int32 dwDecompressedSize = BitConverter.ToInt32(lpBuffer, 4);

                    if (dwCompressedSize != dwDecompressedSize)
                    {
                        lpBuffer = TObbStream.ReadBytes(dwCompressedSize);

                        lpBuffer = ObbCipher.iDecryptData(lpBuffer, lpBuffer.Length, dwHash, 8);

                        lpBuffer = LZ4.iDecompress(lpBuffer, dwDecompressedSize);

                        return lpBuffer;
                    }
                    else
                    {
                        lpBuffer = TObbStream.ReadBytes(dwCompressedSize);

                        return lpBuffer;
                    }
                }
                else
                {
                    TObbStream.Seek(-4, SeekOrigin.Current);

                    var lpBuffer = TObbStream.ReadBytes(dwDataSize);

                    return lpBuffer;
                }
            }

            return null;
        }

        public static void iDoIt(String m_ObbFile, String m_DstFolder)
        {
            using (FileStream TObbStream = File.OpenRead(m_ObbFile))
            {
                var lpTable = iReadDecryptData(TObbStream, Path.GetFileName(m_ObbFile));

                if (lpTable.Length != 0)
                {
                    using (var TEntryReader = new MemoryStream(lpTable))
                    {
                        do
                        {
                            Int32 dwDataSize = TEntryReader.ReadInt32();
                            String m_FileName = TEntryReader.ReadStringLength();

                            var lpBuffer = iReadDecryptData(TObbStream, Path.GetFileName(m_FileName), dwDataSize);

                            String m_FullPath = m_DstFolder + m_FileName.Replace("/", @"\");

                            Utils.iSetInfo("[UNPACKING]: " + m_FileName);
                            Utils.iCreateDirectory(m_FullPath);

                            File.WriteAllBytes(m_FullPath, lpBuffer);
                        }
                        while (TEntryReader.Position != TEntryReader.Length);

                        TEntryReader.Dispose();
                    }
                }

                TObbStream.Dispose();
            }
        }
    }
}
