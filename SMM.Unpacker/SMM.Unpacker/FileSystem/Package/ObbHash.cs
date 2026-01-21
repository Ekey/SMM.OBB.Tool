using System;
using System.Text;

namespace SMM.Unpacker
{
    class ObbHash
    {
        private static UInt32 iGetDataHash32(Byte[] lpBuffer, UInt32 dwHash = 0)
        {
            for (Int32 i = 0; i < lpBuffer.Length; i++)
            {
                dwHash = 65599 * (dwHash + lpBuffer[i]);
            }

            return dwHash;
        }

        public static UInt32 iGetStringHash32(String m_String, Encoding m_Encoding = null)
        {
            m_Encoding = m_Encoding ?? Encoding.ASCII;

            Byte[] lpBuffer = m_Encoding.GetBytes(m_String.ToLower());

            return iGetDataHash32(lpBuffer);
        }
    }
}
