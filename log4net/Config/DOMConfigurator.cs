using System;
using System.IO;
using System.Reflection;
using System.Xml;
using log4net.Repository;

namespace log4net.Config
{
	// Token: 0x0200004D RID: 77
	[Obsolete("Use XmlConfigurator instead of DOMConfigurator")]
	public sealed class DOMConfigurator
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000B10D File Offset: 0x0000930D
		private DOMConfigurator()
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000B118 File Offset: 0x00009318
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure()
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000B12B File Offset: 0x0000932B
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository)
		{
			XmlConfigurator.Configure(repository);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000B135 File Offset: 0x00009335
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(XmlElement element)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), element);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000B149 File Offset: 0x00009349
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository, XmlElement element)
		{
			XmlConfigurator.Configure(repository, element);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000B154 File Offset: 0x00009354
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(FileInfo configFile)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000B168 File Offset: 0x00009368
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(Stream configStream)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configStream);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000B17C File Offset: 0x0000937C
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository, FileInfo configFile)
		{
			XmlConfigurator.Configure(repository, configFile);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000B187 File Offset: 0x00009387
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository, Stream configStream)
		{
			XmlConfigurator.Configure(repository, configStream);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000B192 File Offset: 0x00009392
		[Obsolete("Use XmlConfigurator.ConfigureAndWatch instead of DOMConfigurator.ConfigureAndWatch")]
		public static void ConfigureAndWatch(FileInfo configFile)
		{
			XmlConfigurator.ConfigureAndWatch(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B1A6 File Offset: 0x000093A6
		[Obsolete("Use XmlConfigurator.ConfigureAndWatch instead of DOMConfigurator.ConfigureAndWatch")]
		public static void ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			XmlConfigurator.ConfigureAndWatch(repository, configFile);
		}
	}
}
