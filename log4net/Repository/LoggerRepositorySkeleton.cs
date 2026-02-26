using System;
using System.Collections;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	// Token: 0x020000C9 RID: 201
	public abstract class LoggerRepositorySkeleton : ILoggerRepository
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060005C3 RID: 1475 RVA: 0x000169AC File Offset: 0x00014BAC
		// (remove) Token: 0x060005C4 RID: 1476 RVA: 0x000169E8 File Offset: 0x00014BE8
		private event LoggerRepositoryShutdownEventHandler m_shutdownEvent;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060005C5 RID: 1477 RVA: 0x00016A24 File Offset: 0x00014C24
		// (remove) Token: 0x060005C6 RID: 1478 RVA: 0x00016A60 File Offset: 0x00014C60
		private event LoggerRepositoryConfigurationResetEventHandler m_configurationResetEvent;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060005C7 RID: 1479 RVA: 0x00016A9C File Offset: 0x00014C9C
		// (remove) Token: 0x060005C8 RID: 1480 RVA: 0x00016AD8 File Offset: 0x00014CD8
		private event LoggerRepositoryConfigurationChangedEventHandler m_configurationChangedEvent;

		// Token: 0x060005C9 RID: 1481 RVA: 0x00016B14 File Offset: 0x00014D14
		protected LoggerRepositorySkeleton() : this(new PropertiesDictionary())
		{
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00016B24 File Offset: 0x00014D24
		protected LoggerRepositorySkeleton(PropertiesDictionary properties)
		{
			this.m_properties = properties;
			this.m_rendererMap = new RendererMap();
			this.m_pluginMap = new PluginMap(this);
			this.m_levelMap = new LevelMap();
			this.m_configurationMessages = EmptyCollection.Instance;
			this.m_configured = false;
			this.AddBuiltinLevels();
			this.m_threshold = Level.All;
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00016B88 File Offset: 0x00014D88
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00016BA0 File Offset: 0x00014DA0
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00016BAC File Offset: 0x00014DAC
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00016BC4 File Offset: 0x00014DC4
		public virtual Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				if (value != null)
				{
					this.m_threshold = value;
				}
				else
				{
					LogLog.Warn(LoggerRepositorySkeleton.declaringType, "LoggerRepositorySkeleton: Threshold cannot be set to null. Setting to ALL");
					this.m_threshold = Level.All;
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00016C08 File Offset: 0x00014E08
		public virtual RendererMap RendererMap
		{
			get
			{
				return this.m_rendererMap;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00016C20 File Offset: 0x00014E20
		public virtual PluginMap PluginMap
		{
			get
			{
				return this.m_pluginMap;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00016C38 File Offset: 0x00014E38
		public virtual LevelMap LevelMap
		{
			get
			{
				return this.m_levelMap;
			}
		}

		// Token: 0x060005D2 RID: 1490
		public abstract ILogger Exists(string name);

		// Token: 0x060005D3 RID: 1491
		public abstract ILogger[] GetCurrentLoggers();

		// Token: 0x060005D4 RID: 1492
		public abstract ILogger GetLogger(string name);

		// Token: 0x060005D5 RID: 1493 RVA: 0x00016C50 File Offset: 0x00014E50
		public virtual void Shutdown()
		{
			foreach (IPlugin plugin in this.PluginMap.AllPlugins)
			{
				plugin.Shutdown();
			}
			this.OnShutdown(null);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00016CC0 File Offset: 0x00014EC0
		public virtual void ResetConfiguration()
		{
			this.m_rendererMap.Clear();
			this.m_levelMap.Clear();
			this.m_configurationMessages = EmptyCollection.Instance;
			this.AddBuiltinLevels();
			this.Configured = false;
			this.OnConfigurationReset(null);
		}

		// Token: 0x060005D7 RID: 1495
		public abstract void Log(LoggingEvent logEvent);

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00016D00 File Offset: 0x00014F00
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x00016D18 File Offset: 0x00014F18
		public virtual bool Configured
		{
			get
			{
				return this.m_configured;
			}
			set
			{
				this.m_configured = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00016D24 File Offset: 0x00014F24
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x00016D3C File Offset: 0x00014F3C
		public virtual ICollection ConfigurationMessages
		{
			get
			{
				return this.m_configurationMessages;
			}
			set
			{
				this.m_configurationMessages = value;
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060005DC RID: 1500 RVA: 0x00016D46 File Offset: 0x00014F46
		// (remove) Token: 0x060005DD RID: 1501 RVA: 0x00016D51 File Offset: 0x00014F51
		public event LoggerRepositoryShutdownEventHandler ShutdownEvent
		{
			add
			{
				this.m_shutdownEvent += value;
			}
			remove
			{
				this.m_shutdownEvent -= value;
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060005DE RID: 1502 RVA: 0x00016D5C File Offset: 0x00014F5C
		// (remove) Token: 0x060005DF RID: 1503 RVA: 0x00016D67 File Offset: 0x00014F67
		public event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset
		{
			add
			{
				this.m_configurationResetEvent += value;
			}
			remove
			{
				this.m_configurationResetEvent -= value;
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060005E0 RID: 1504 RVA: 0x00016D72 File Offset: 0x00014F72
		// (remove) Token: 0x060005E1 RID: 1505 RVA: 0x00016D7D File Offset: 0x00014F7D
		public event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged
		{
			add
			{
				this.m_configurationChangedEvent += value;
			}
			remove
			{
				this.m_configurationChangedEvent -= value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00016D88 File Offset: 0x00014F88
		public PropertiesDictionary Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		// Token: 0x060005E3 RID: 1507
		public abstract IAppender[] GetAppenders();

		// Token: 0x060005E4 RID: 1508 RVA: 0x00016DA0 File Offset: 0x00014FA0
		private void AddBuiltinLevels()
		{
			this.m_levelMap.Add(Level.Off);
			this.m_levelMap.Add(Level.Emergency);
			this.m_levelMap.Add(Level.Fatal);
			this.m_levelMap.Add(Level.Alert);
			this.m_levelMap.Add(Level.Critical);
			this.m_levelMap.Add(Level.Severe);
			this.m_levelMap.Add(Level.Error);
			this.m_levelMap.Add(Level.Warn);
			this.m_levelMap.Add(Level.Notice);
			this.m_levelMap.Add(Level.Info);
			this.m_levelMap.Add(Level.Debug);
			this.m_levelMap.Add(Level.Fine);
			this.m_levelMap.Add(Level.Trace);
			this.m_levelMap.Add(Level.Finer);
			this.m_levelMap.Add(Level.Verbose);
			this.m_levelMap.Add(Level.Finest);
			this.m_levelMap.Add(Level.All);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00016ED0 File Offset: 0x000150D0
		public virtual void AddRenderer(Type typeToRender, IObjectRenderer rendererInstance)
		{
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (rendererInstance == null)
			{
				throw new ArgumentNullException("rendererInstance");
			}
			this.m_rendererMap.Put(typeToRender, rendererInstance);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00016F20 File Offset: 0x00015120
		protected virtual void OnShutdown(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryShutdownEventHandler shutdownEvent = this.m_shutdownEvent;
			if (shutdownEvent != null)
			{
				shutdownEvent(this, e);
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00016F5C File Offset: 0x0001515C
		protected virtual void OnConfigurationReset(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationResetEventHandler configurationResetEvent = this.m_configurationResetEvent;
			if (configurationResetEvent != null)
			{
				configurationResetEvent(this, e);
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00016F98 File Offset: 0x00015198
		protected virtual void OnConfigurationChanged(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationChangedEventHandler configurationChangedEvent = this.m_configurationChangedEvent;
			if (configurationChangedEvent != null)
			{
				configurationChangedEvent(this, e);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00016FD4 File Offset: 0x000151D4
		public void RaiseConfigurationChanged(EventArgs e)
		{
			this.OnConfigurationChanged(e);
		}

		// Token: 0x04000251 RID: 593
		private string m_name;

		// Token: 0x04000252 RID: 594
		private RendererMap m_rendererMap;

		// Token: 0x04000253 RID: 595
		private PluginMap m_pluginMap;

		// Token: 0x04000254 RID: 596
		private LevelMap m_levelMap;

		// Token: 0x04000255 RID: 597
		private Level m_threshold;

		// Token: 0x04000256 RID: 598
		private bool m_configured;

		// Token: 0x04000257 RID: 599
		private ICollection m_configurationMessages;

		// Token: 0x0400025B RID: 603
		private PropertiesDictionary m_properties;

		// Token: 0x0400025C RID: 604
		private static readonly Type declaringType = typeof(LoggerRepositorySkeleton);
	}
}
