using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YuYue.Common.DEncrypt
{
	// Token: 0x0200002A RID: 42
	public class RSACryption
	{
		// Token: 0x06000215 RID: 533 RVA: 0x00013740 File Offset: 0x00011940
		public void RSAKey(out string xmlKeys, out string xmlPublicKey)
		{
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			xmlKeys = rsa.ToXmlString(true);
			xmlPublicKey = rsa.ToXmlString(false);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00013768 File Offset: 0x00011968
		public string RSAEncrypt(string xmlPublicKey, string m_strEncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] PlainTextBArray = new UnicodeEncoding().GetBytes(m_strEncryptString);
			return Convert.ToBase64String(rsacryptoServiceProvider.Encrypt(PlainTextBArray, false));
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00013799 File Offset: 0x00011999
		public string RSAEncrypt(string xmlPublicKey, byte[] EncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			return Convert.ToBase64String(rsacryptoServiceProvider.Encrypt(EncryptString, false));
		}

		// Token: 0x06000218 RID: 536 RVA: 0x000137B4 File Offset: 0x000119B4
		public string RSADecrypt(string xmlPrivateKey, string m_strDecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] PlainTextBArray = Convert.FromBase64String(m_strDecryptString);
			byte[] DypherTextBArray = rsacryptoServiceProvider.Decrypt(PlainTextBArray, false);
			return new UnicodeEncoding().GetString(DypherTextBArray);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000137E8 File Offset: 0x000119E8
		public string RSADecrypt(string xmlPrivateKey, byte[] DecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] DypherTextBArray = rsacryptoServiceProvider.Decrypt(DecryptString, false);
			return new UnicodeEncoding().GetString(DypherTextBArray);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00013814 File Offset: 0x00011A14
		public bool GetHash(string m_strSource, ref byte[] HashData)
		{
			HashAlgorithm MD5 = HashAlgorithm.Create("MD5");
			byte[] Buffer = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			HashData = MD5.ComputeHash(Buffer);
			return true;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00013848 File Offset: 0x00011A48
		public bool GetHash(string m_strSource, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] Buffer = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			byte[] HashData = hashAlgorithm.ComputeHash(Buffer);
			strHashData = Convert.ToBase64String(HashData);
			return true;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00013880 File Offset: 0x00011A80
		public bool GetHash(FileStream objFile, ref byte[] HashData)
		{
			HashAlgorithm MD5 = HashAlgorithm.Create("MD5");
			HashData = MD5.ComputeHash(objFile);
			objFile.Close();
			return true;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000138A8 File Offset: 0x00011AA8
		public bool GetHash(FileStream objFile, ref string strHashData)
		{
			byte[] HashData = HashAlgorithm.Create("MD5").ComputeHash(objFile);
			objFile.Close();
			strHashData = Convert.ToBase64String(HashData);
			return true;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000138D8 File Offset: 0x00011AD8
		public bool SignatureFormatter(string p_strKeyPrivate, byte[] HashbyteSignature, ref byte[] EncryptedSignatureData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter RSAFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			RSAFormatter.SetHashAlgorithm("MD5");
			EncryptedSignatureData = RSAFormatter.CreateSignature(HashbyteSignature);
			return true;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0001390C File Offset: 0x00011B0C
		public bool SignatureFormatter(string p_strKeyPrivate, byte[] HashbyteSignature, ref string m_strEncryptedSignatureData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			byte[] EncryptedSignatureData = rsapkcs1SignatureFormatter.CreateSignature(HashbyteSignature);
			m_strEncryptedSignatureData = Convert.ToBase64String(EncryptedSignatureData);
			return true;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00013948 File Offset: 0x00011B48
		public bool SignatureFormatter(string p_strKeyPrivate, string m_strHashbyteSignature, ref byte[] EncryptedSignatureData)
		{
			byte[] HashbyteSignature = Convert.FromBase64String(m_strHashbyteSignature);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter RSAFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			RSAFormatter.SetHashAlgorithm("MD5");
			EncryptedSignatureData = RSAFormatter.CreateSignature(HashbyteSignature);
			return true;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00013984 File Offset: 0x00011B84
		public bool SignatureFormatter(string p_strKeyPrivate, string m_strHashbyteSignature, ref string m_strEncryptedSignatureData)
		{
			byte[] HashbyteSignature = Convert.FromBase64String(m_strHashbyteSignature);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			byte[] EncryptedSignatureData = rsapkcs1SignatureFormatter.CreateSignature(HashbyteSignature);
			m_strEncryptedSignatureData = Convert.ToBase64String(EncryptedSignatureData);
			return true;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000139C4 File Offset: 0x00011BC4
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, byte[] DeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x000139F0 File Offset: 0x00011BF0
		public bool SignatureDeformatter(string p_strKeyPublic, string p_strHashbyteDeformatter, byte[] DeformatterData)
		{
			byte[] HashbyteDeformatter = Convert.FromBase64String(p_strHashbyteDeformatter);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00013A2C File Offset: 0x00011C2C
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, string p_strDeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			byte[] DeformatterData = Convert.FromBase64String(p_strDeformatterData);
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00013A68 File Offset: 0x00011C68
		public bool SignatureDeformatter(string p_strKeyPublic, string p_strHashbyteDeformatter, string p_strDeformatterData)
		{
			byte[] HashbyteDeformatter = Convert.FromBase64String(p_strHashbyteDeformatter);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			byte[] DeformatterData = Convert.FromBase64String(p_strDeformatterData);
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}
	}
}
