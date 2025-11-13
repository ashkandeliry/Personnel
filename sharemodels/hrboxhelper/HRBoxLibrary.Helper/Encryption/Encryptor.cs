using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace HRBoxLibrary.Helper.Encryption
{
    public class Encryptor
    {
        /// <summary>
        /// رمز گذاری یک آرایه
        /// </summary>
        /// <param name="clearData">اطلاعات خام</param>
        /// <param name="Key">کد رمز</param>
        /// <param name="IV">وکتور آماده سازی</param>
        public byte[] Encrypt(byte[] clearData, byte[] Key, byte[] IV)
        {
            MemoryStream ms = new MemoryStream();
            Rijndael alg = Rijndael.Create();

            alg.Key = Key;
            alg.IV = IV;

            CryptoStream cs = new CryptoStream(ms,
                alg.CreateEncryptor(), CryptoStreamMode.Write);

            cs.Write(clearData, 0, clearData.Length);
            cs.Close();

            return ms.ToArray();
        }

        /// <summary>
        /// رمز گذاری یک رشته
        /// </summary>
        /// <param name="clearText">اطلاعات خام</param>
        /// <param name="Password">کد رمز</param>
        public string Encrypt(string clearText, string Password)
        {
            try
            {
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);

                PasswordDeriveBytes pdb = new PasswordDeriveBytes(Password,
                    new byte[] {(byte)'A', (byte)'-', (byte)'H', (byte)'.', (byte)'M',
                    (byte)'.', (byte)'O', (byte)'j', (byte)'v', (byte)'a', (byte)'r'});
                //Ivan Medvedev
                //{0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76}); 

                byte[] encryptedData = Encrypt(clearBytes, pdb.GetBytes(32), pdb.GetBytes(16));

                return Convert.ToBase64String(encryptedData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        /// <summary>
        /// رمز گشایی یک آرایه
        /// </summary>
        /// <param name="cipherData">اطلاعات رمز شده</param>
        /// <param name="Key">کد رمز</param>
        /// <param name="IV">وکتور آماده سازی</param>
        public byte[] Decrypt(byte[] cipherData, byte[] Key, byte[] IV)
        {
            MemoryStream ms = new MemoryStream();
            Rijndael alg = Rijndael.Create();

            alg.Key = Key;
            alg.IV = IV;

            CryptoStream cs = new CryptoStream(ms, alg.CreateDecryptor(), CryptoStreamMode.Write);

            cs.Write(cipherData, 0, cipherData.Length);
            cs.Close();

            return ms.ToArray();
        }

        /// <summary>
        /// رمز گشایی یک رشته
        /// </summary>
        /// <param name="cipherText">اطلاعات رمز شده</param>
        /// <param name="Password">کد رمز</param>
        public string Decrypt(string cipherText, string Password)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            PasswordDeriveBytes pdb = new PasswordDeriveBytes(Password,
                new byte[] {(byte)'A', (byte)'-', (byte)'H', (byte)'.', (byte)'M',
                    (byte)'.', (byte)'O', (byte)'j', (byte)'v', (byte)'a', (byte)'r'});
            //Ivan Medvedev
            //{0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76}); 
            byte[] decryptedData = Decrypt(cipherBytes, pdb.GetBytes(32), pdb.GetBytes(16));

            return Encoding.Unicode.GetString(decryptedData);
        }

    }
    public class Hash_
    {
        public static string EncryptionHashKey() { return "Mix.6810"; }
    }

}
