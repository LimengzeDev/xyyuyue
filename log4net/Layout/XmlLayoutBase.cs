using System;
using System.IO;
using System.Xml;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout
{
	// Token: 0x020000B2 RID: 178
	public abstract class XmlLayoutBase : LayoutSkeleton
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x0001412A File Offset: 0x0001232A
		protected XmlLayoutBase() : this(false)
		{
			this.IgnoresException = false;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001413E File Offset: 0x0001233E
		protected XmlLayoutBase(bool locationInfo)
		{
			this.IgnoresException = false;
			this.m_locationInfo = locationInfo;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0001416C File Offset: 0x0001236C
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00014184 File Offset: 0x00012384
		public bool LocationInfo
		{
			get
			{
				return this.m_locationInfo;
			}
			set
			{
				this.m_locationInfo = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00014190 File Offset: 0x00012390
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x000141A8 File Offset: 0x000123A8
		public string InvalidCharReplacement
		{
			get
			{
				return this.m_invalidCharReplacement;
			}
			set
			{
				this.m_invalidCharReplacement = value;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000141B2 File Offset: 0x000123B2
		public override void ActivateOptions()
		{
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x000141B8 File Offset: 0x000123B8
		public override string ContentType
		{
			get
			{
				return "text/xml";
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000141D0 File Offset: 0x000123D0
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new ProtectCloseTextWriter(writer));
			xmlTextWriter.Formatting = Formatting.None;
			xmlTextWriter.Namespaces = false;
			this.FormatXml(xmlTextWriter, loggingEvent);
			xmlTextWriter.WriteWhitespace(SystemInfo.NewLine);
			xmlTextWriter.Close();
		}

		// Token: 0x06000501 RID: 1281
		protected abstract void FormatXml(XmlWriter writer, LoggingEvent loggingEvent);

		// Token: 0x04000211 RID: 529
		private bool m_locationInfo = false;

		// Token: 0x04000212 RID: 530
		private string m_invalidCharReplacement = "?";
	}
}
