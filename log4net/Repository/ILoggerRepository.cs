using System;
using System.Collections;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	// Token: 0x020000C8 RID: 200
	public interface ILoggerRepository
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005AA RID: 1450
		// (set) Token: 0x060005AB RID: 1451
		string Name { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005AC RID: 1452
		RendererMap RendererMap { get; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005AD RID: 1453
		PluginMap PluginMap { get; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005AE RID: 1454
		LevelMap LevelMap { get; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005AF RID: 1455
		// (set) Token: 0x060005B0 RID: 1456
		Level Threshold { get; set; }

		// Token: 0x060005B1 RID: 1457
		ILogger Exists(string name);

		// Token: 0x060005B2 RID: 1458
		ILogger[] GetCurrentLoggers();

		// Token: 0x060005B3 RID: 1459
		ILogger GetLogger(string name);

		// Token: 0x060005B4 RID: 1460
		void Shutdown();

		// Token: 0x060005B5 RID: 1461
		void ResetConfiguration();

		// Token: 0x060005B6 RID: 1462
		void Log(LoggingEvent logEvent);

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005B7 RID: 1463
		// (set) Token: 0x060005B8 RID: 1464
		bool Configured { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005B9 RID: 1465
		// (set) Token: 0x060005BA RID: 1466
		ICollection ConfigurationMessages { get; set; }

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005BB RID: 1467
		// (remove) Token: 0x060005BC RID: 1468
		event LoggerRepositoryShutdownEventHandler ShutdownEvent;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060005BD RID: 1469
		// (remove) Token: 0x060005BE RID: 1470
		event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060005BF RID: 1471
		// (remove) Token: 0x060005C0 RID: 1472
		event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged;

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005C1 RID: 1473
		PropertiesDictionary Properties { get; }

		// Token: 0x060005C2 RID: 1474
		IAppender[] GetAppenders();
	}
}
