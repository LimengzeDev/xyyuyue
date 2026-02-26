using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace YuYue.Common
{
	// Token: 0x0200001B RID: 27
	public class RequestHelper
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00008891 File Offset: 0x00006A91
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00008899 File Offset: 0x00006A99
		public WebProxy SetProxy { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000088A2 File Offset: 0x00006AA2
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000088AA File Offset: 0x00006AAA
		public Encoding RequestEncoding
		{
			get
			{
				return this.defaultCode;
			}
			set
			{
				this.defaultCode = value;
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000088B4 File Offset: 0x00006AB4
		public string RequestWithGet(string url)
		{
			string result;
			try
			{
				HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(new Uri(url));
				if (this.SetProxy != null)
				{
					ServicePointManager.ServerCertificateValidationCallback = ((object <p0>, X509Certificate <p1>, X509Chain <p2>, SslPolicyErrors <p3>) => true);
					httpReq.Proxy = this.SetProxy;
				}
				httpReq.Method = "GET";
				StreamReader streamReader = new StreamReader(((HttpWebResponse)httpReq.GetResponse()).GetResponseStream());
				string str = streamReader.ReadToEnd();
				streamReader.Close();
				result = str;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000894C File Offset: 0x00006B4C
		public string RequestWithPost(string url, string transData, string type = "application/x-www-form-urlencoded")
		{
			string result;
			try
			{
				ServicePointManager.Expect100Continue = false;
				Uri uri = new Uri(url);
				if (uri.Scheme == "https")
				{
					ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(RequestHelper.CheckValidationResult);
				}
				HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(uri);
				if (this.SetProxy != null)
				{
					ServicePointManager.ServerCertificateValidationCallback = ((object <p0>, X509Certificate <p1>, X509Chain <p2>, SslPolicyErrors <p3>) => true);
					httpReq.Proxy = this.SetProxy;
				}
				httpReq.Method = "POST";
				httpReq.ContentType = type;
				byte[] bytes = this.RequestEncoding.GetBytes(transData);
				httpReq.ContentLength = (long)bytes.Length;
				Stream requestStream = httpReq.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Flush();
				result = new StreamReader(((HttpWebResponse)httpReq.GetResponse()).GetResponseStream(), this.RequestEncoding).ReadToEnd();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00008A40 File Offset: 0x00006C40
		private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateNotAvailable) != SslPolicyErrors.RemoteCertificateNotAvailable)
			{
				return true;
			}
			throw new Exception("通讯异常");
		}

		// Token: 0x04000063 RID: 99
		private Encoding defaultCode = Encoding.UTF8;
	}
}
