using System;

namespace SMM.Unpacker
{
    class ObbCipher
    {
        private static UInt32 iGetNextKey(UInt32 dwSeed)
        {
            dwSeed = (dwSeed ^ 61) ^ (dwSeed >> 16);
            dwSeed = dwSeed + (dwSeed << 3);
            dwSeed = dwSeed ^ (dwSeed >> 4);
            dwSeed = dwSeed * 0x27D4EB2D;
            dwSeed = dwSeed ^ (dwSeed >> 15);

            return dwSeed;
        }

        private static Byte[] iDecodeBase64Key(String m_Key)
        {
            if (!m_Key.EndsWith("="))
                m_Key += "=";

            return Convert.FromBase64String(m_Key);
        }

        private static Byte[] iDecryptKey(Byte[] m_Key)
        {
            Int32 dwOffset = 0;
            UInt32 dwSeed = 0x5F148D4B;

            for (Int32 i = 0; i < m_Key.Length >> 2; i++, dwOffset += 4)
            {
                dwSeed = iGetNextKey(dwSeed);
                UInt32 dwData = BitConverter.ToUInt32(m_Key, dwOffset);

                dwData = dwData - dwSeed;

                m_Key[dwOffset + 0] = (Byte)dwData;
                m_Key[dwOffset + 1] = (Byte)(dwData >> 8);
                m_Key[dwOffset + 2] = (Byte)(dwData >> 16);
                m_Key[dwOffset + 3] = (Byte)(dwData >> 24);
            }

            return m_Key;
        }

        private static UInt32[] iInitializeKeys()
        {
            // Sine Mora - McLaXCI3KUE
            var lpKey = iDecodeBase64Key("McLaXCI3KUE");

            // Imperium Galactica II - 6fCoWoWJGGw
            //var lpKey = iDecodeBase64Key("6fCoWoWJGGw");

            lpKey = iDecryptKey(lpKey);
            UInt32[] dwKeys = new UInt32[2];

            dwKeys[0] = BitConverter.ToUInt32(lpKey, 0);
            dwKeys[1] = BitConverter.ToUInt32(lpKey, 4);

            return dwKeys;
        }

        public static Byte[] iDecryptData(Byte[] lpBuffer, Int32 dwSize, UInt32 dwHash, Int32 dwOffset)
        {
            UInt32[] dwDecryptedKeys = iInitializeKeys();

            UInt32 dwKey1 = iGetNextKey(dwHash) + dwDecryptedKeys[1];
            UInt32 dwKey2 = iGetNextKey(dwHash + 0x544836) + dwDecryptedKeys[0];

            UInt32 dwBlockIndex = (UInt32)(16 * (dwOffset / 16)) >> 2;

            UInt32 dwState1 = 0;
            UInt32 dwState2 = 0;

            for (Int32 i = -(dwOffset % 16); i < dwSize; i += 4)
            {
                if ((dwBlockIndex & 3) == 0)
                {
                    UInt32 dwTemp = iGetNextKey(dwBlockIndex >> 2);

                    dwState1 = dwTemp ^ dwKey1;
                    dwState2 = dwTemp ^ dwKey2;
                }

                UInt32 dwActiveState;

                if ((dwBlockIndex & 1) != 0)
                {
                    dwState1 = iGetNextKey(dwState1);
                    dwActiveState = dwState1;
                }
                else
                {
                    dwState2 = iGetNextKey(dwState2);
                    dwActiveState = dwState2;
                }

                dwBlockIndex++;

                if (i < -3) continue;

                Int32 dwStart = (i < 0) ? -i : 0;
                Int32 dwEnd = (dwSize - i < 4) ? (dwSize - i) : 4;

                for (Int32 j = dwStart; j < dwEnd; ++j)
                {
                    lpBuffer[i + j] ^= (Byte)(dwActiveState >> (8 * j));
                }
            }

            return lpBuffer;
        }
    }
}
