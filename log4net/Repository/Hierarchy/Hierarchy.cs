using System;
using System.Collections;
using System.Xml;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000CC RID: 204
	public class Hierarchy : LoggerRepositorySkeleton, IBasicRepositoryConfigurator, IXmlRepositoryConfigurator
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060005EE RID: 1518 RVA: 0x00016FF0 File Offset: 0x000151F0
		// (remove) Token: 0x060005EF RID: 1519 RVA: 0x00016FFB File Offset: 0x000151FB
		public event LoggerCreationEventHandler LoggerCreatedEvent
		{
			add
			{
				this.m_loggerCreatedEvent += value;
			}
			remove
			{
				this.m_loggerCreatedEvent -= value;
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00017006 File Offset: 0x00015206
		public Hierarchy() : this(new DefaultLoggerFactory())
		{
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00017016 File Offset: 0x00015216
		public Hierarchy(PropertiesDictionary properties) : this(properties, new DefaultLoggerFactory())
		{
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00017027 File Offset: 0x00015227
		public Hierarchy(ILoggerFactory loggerFactory) : this(new PropertiesDictionary(), loggerFactory)
		{
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00017038 File Offset: 0x00015238
		public Hierarchy(PropertiesDictionary properties, ILoggerFactory loggerFactory) : base(properties)
		{
			if (loggerFactory == null)
			{
				throw new ArgumentNullException("loggerFactory");
			}
			this.m_defaultFactory = loggerFactory;
			this.m_ht = Hashtable.Synchronized(new Hashtable());
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00017084 File Offset: 0x00015284
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0001709C File Offset: 0x0001529C
		public bool EmittedNoAppenderWarning
		{
			get
			{
				return this.m_emittedNoAppenderWarning;
			}
			set
			{
				this.m_emittedNoAppenderWarning = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x000170A8 File Offset: 0x000152A8
		public Logger Root
		{
			get
			{
				if (this.m_root == null)
				{
					lock (this)
					{
						if (this.m_root == null)
						{
							Logger logger = this.m_defaultFactory.CreateLogger(this, null);
							logger.Hierarchy = this;
							this.m_root = logger;
						}
					}
				}
				return this.m_root;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00017138 File Offset: 0x00015338
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00017150 File Offset: 0x00015350
		public ILoggerFactory LoggerFactory
		{
			get
			{
				return this.m_defaultFactory;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_defaultFactory = value;
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001717C File Offset: 0x0001537C
		public override ILogger Exists(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.m_ht[new LoggerKey(name)] as Logger;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000171BC File Offset: 0x000153BC
		public override ILogger[] GetCurrentLoggers()
		{
			ArrayList arrayList = new ArrayList(this.m_ht.Count);
			foreach (object obj in this.m_ht.Values)
			{
				if (obj is Logger)
				{
					arrayList.Add(obj);
				}
			}
			return (Logger[])arrayList.ToArray(typeof(Logger));
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00017268 File Offset: 0x00015468
		public override ILogger GetLogger(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetLogger(name, this.m_defaultFactory);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000172A0 File Offset: 0x000154A0
		public override void Shutdown()
		{
			LogLog.Debug(Hierarchy.declaringType, "Shutdown called on Hierarchy [" + this.Name + "]");
			this.Root.CloseNestedAppenders();
			lock (this.m_ht)
			{
				ILogger[] currentLoggers = this.GetCurrentLoggers();
				foreach (Logger logger in currentLoggers)
				{
					logger.CloseNestedAppenders();
				}
				this.Root.RemoveAllAppenders();
				foreach (Logger logger in currentLoggers)
				{
					logger.RemoveAllAppenders();
				}
			}
			base.Shutdown();
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00017390 File Offset: 0x00015590
		public override void ResetConfiguration()
		{
			this.Root.Level = this.LevelMap.LookupWithDefault(Level.Debug);
			this.Threshold = this.LevelMap.LookupWithDefault(Level.All);
			lock (this.m_ht)
			{
				this.Shutdown();
				foreach (Logger logger in this.GetCurrentLoggers())
				{
					logger.Level = null;
					logger.Additivity = true;
				}
			}
			base.ResetConfiguration();
			this.OnConfigurationChanged(null);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001745C File Offset: 0x0001565C
		public override void Log(LoggingEvent logEvent)
		{
			if (logEvent == null)
			{
				throw new ArgumentNullException("logEvent");
			}
			this.GetLogger(logEvent.LoggerName, this.m_defaultFactory).Log(logEvent);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001749C File Offset: 0x0001569C
		public override IAppender[] GetAppenders()
		{
			ArrayList arrayList = new ArrayList();
			Hierarchy.CollectAppenders(arrayList, this.Root);
			foreach (Logger container in this.GetCurrentLoggers())
			{
				Hierarchy.CollectAppenders(arrayList, container);
			}
			return (IAppender[])arrayList.ToArray(typeof(IAppender));
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001750C File Offset: 0x0001570C
		private static void CollectAppender(ArrayList appenderList, IAppender appender)
		{
			if (!appenderList.Contains(appender))
			{
				appenderList.Add(appender);
				IAppenderAttachable appenderAttachable = appender as IAppenderAttachable;
				if (appenderAttachable != null)
				{
					Hierarchy.CollectAppenders(appenderList, appenderAttachable);
				}
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00017548 File Offset: 0x00015748
		private static void CollectAppenders(ArrayList appenderList, IAppenderAttachable container)
		{
			foreach (IAppender appender in container.Appenders)
			{
				Hierarchy.CollectAppender(appenderList, appender);
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000175AC File Offset: 0x000157AC
		void IBasicRepositoryConfigurator.Configure(IAppender appender)
		{
			this.BasicRepositoryConfigure(new IAppender[]
			{
				appender
			});
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000175CD File Offset: 0x000157CD
		void IBasicRepositoryConfigurator.Configure(params IAppender[] appenders)
		{
			this.BasicRepositoryConfigure(appenders);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000175D8 File Offset: 0x000157D8
		protected void BasicRepositoryConfigure(params IAppender[] appenders)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				foreach (IAppender newAppender in appenders)
				{
					this.Root.AddAppender(newAppender);
				}
			}
			this.Configured = true;
			this.ConfigurationMessages = arrayList;
			this.OnConfigurationChanged(new ConfigurationChangedEventArgs(arrayList));
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00017668 File Offset: 0x00015868
		void IXmlRepositoryConfigurator.Configure(XmlElement element)
		{
			this.XmlRepositoryConfigure(element);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00017674 File Offset: 0x00015874
		protected void XmlRepositoryConfigure(XmlElement element)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlHierarchyConfigurator xmlHierarchyConfigurator = new XmlHierarchyConfigurator(this);
				xmlHierarchyConfigurator.Configure(element);
			}
			this.Configured = true;
			this.ConfigurationMessages = arrayList;
			this.OnConfigurationChanged(new ConfigurationChangedEventArgs(arrayList));
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000176E0 File Offset: 0x000158E0
		public bool IsDisabled(Level level)
		{
			if (level == null)
			{
				throw new ArgumentNullException("level");
			}
			return !this.Configured || this.Threshold > level;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00017728 File Offset: 0x00015928
		public void Clear()
		{
			this.m_ht.Clear();
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00017738 File Offset: 0x00015938
		public Logger GetLogger(string name, ILoggerFactory factory)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			LoggerKey key = new LoggerKey(name);
			Logger result;
			lock (this.m_ht)
			{
				object obj = this.m_ht[key];
				if (obj == null)
				{
					Logger logger = factory.CreateLogger(this, name);
					logger.Hierarchy = this;
					this.m_ht[key] = logger;
					this.UpdateParents(logger);
					this.OnLoggerCreationEvent(logger);
					result = logger;
				}
				else
				{
					Logger logger2 = obj as Logger;
					if (logger2 != null)
					{
						result = logger2;
					}
					else
					{
						ProvisionNode provisionNode = obj as ProvisionNode;
						if (provisionNode != null)
						{
							Logger logger = factory.CreateLogger(this, name);
							logger.Hierarchy = this;
							this.m_ht[key] = logger;
							Hierarchy.UpdateChildren(provisionNode, logger);
							this.UpdateParents(logger);
							this.OnLoggerCreationEvent(logger);
							result = logger;
						}
						else
						{
							result = null;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001787C File Offset: 0x00015A7C
		protected virtual void OnLoggerCreationEvent(Logger logger)
		{
			LoggerCreationEventHandler loggerCreatedEvent = this.m_loggerCreatedEvent;
			if (loggerCreatedEvent != null)
			{
				loggerCreatedEvent(this, new LoggerCreationEventArgs(logger));
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000178AC File Offset: 0x00015AAC
		private void UpdateParents(Logger log)
		{
			string name = log.Name;
			int length = name.Length;
			bool flag = false;
			for (int i = name.LastIndexOf('.', length - 1); i >= 0; i = name.LastIndexOf('.', i - 1))
			{
				string name2 = name.Substring(0, i);
				LoggerKey key = new LoggerKey(name2);
				object obj = this.m_ht[key];
				if (obj == null)
				{
					ProvisionNode value = new ProvisionNode(log);
					this.m_ht[key] = value;
				}
				else
				{
					Logger logger = obj as Logger;
					if (logger != null)
					{
						flag = true;
						log.Parent = logger;
						break;
					}
					ProvisionNode provisionNode = obj as ProvisionNode;
					if (provisionNode != null)
					{
						provisionNode.Add(log);
					}
					else
					{
						LogLog.Error(Hierarchy.declaringType, "Unexpected object type [" + obj.GetType() + "] in ht.", new LogException());
					}
				}
				if (i == 0)
				{
					break;
				}
			}
			if (!flag)
			{
				log.Parent = this.Root;
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000179DC File Offset: 0x00015BDC
		private static void UpdateChildren(ProvisionNode pn, Logger log)
		{
			for (int i = 0; i < pn.Count; i++)
			{
				Logger logger = (Logger)pn[i];
				if (!logger.Parent.Name.StartsWith(log.Name))
				{
					log.Parent = logger.Parent;
					logger.Parent = log;
				}
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00017A40 File Offset: 0x00015C40
		internal void AddLevel(Hierarchy.LevelEntry levelEntry)
		{
			if (levelEntry == null)
			{
				throw new ArgumentNullException("levelEntry");
			}
			if (levelEntry.Name == null)
			{
				throw new ArgumentNullException("levelEntry.Name");
			}
			if (levelEntry.Value == -1)
			{
				Level level = this.LevelMap[levelEntry.Name];
				if (level == null)
				{
					throw new InvalidOperationException("Cannot redefine level [" + levelEntry.Name + "] because it is not defined in the LevelMap. To define the level supply the level value.");
				}
				levelEntry.Value = level.Value;
			}
			this.LevelMap.Add(levelEntry.Name, levelEntry.Value, levelEntry.DisplayName);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00017AF8 File Offset: 0x00015CF8
		internal void AddProperty(PropertyEntry propertyEntry)
		{
			if (propertyEntry == null)
			{
				throw new ArgumentNullException("propertyEntry");
			}
			if (propertyEntry.Key == null)
			{
				throw new ArgumentNullException("propertyEntry.Key");
			}
			base.Properties[propertyEntry.Key] = propertyEntry.Value;
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600060F RID: 1551 RVA: 0x00017B50 File Offset: 0x00015D50
		// (remove) Token: 0x06000610 RID: 1552 RVA: 0x00017B8C File Offset: 0x00015D8C
		private event LoggerCreationEventHandler m_loggerCreatedEvent;

		// Token: 0x0400025D RID: 605
		private ILoggerFactory m_defaultFactory;

		// Token: 0x0400025E RID: 606
		private Hashtable m_ht;

		// Token: 0x0400025F RID: 607
		private Logger m_root;

		// Token: 0x04000260 RID: 608
		private bool m_emittedNoAppenderWarning = false;

		// Token: 0x04000262 RID: 610
		private static readonly Type declaringType = typeof(Hierarchy);

		// Token: 0x020000CD RID: 205
		internal class LevelEntry
		{
			// Token: 0x1700014F RID: 335
			// (get) Token: 0x06000612 RID: 1554 RVA: 0x00017BDC File Offset: 0x00015DDC
			// (set) Token: 0x06000613 RID: 1555 RVA: 0x00017BF4 File Offset: 0x00015DF4
			public int Value
			{
				get
				{
					return this.m_levelValue;
				}
				set
				{
					this.m_levelValue = value;
				}
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x06000614 RID: 1556 RVA: 0x00017C00 File Offset: 0x00015E00
			// (set) Token: 0x06000615 RID: 1557 RVA: 0x00017C18 File Offset: 0x00015E18
			public string Name
			{
				get
				{
					return this.m_levelName;
				}
				set
				{
					this.m_levelName = value;
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x06000616 RID: 1558 RVA: 0x00017C24 File Offset: 0x00015E24
			// (set) Token: 0x06000617 RID: 1559 RVA: 0x00017C3C File Offset: 0x00015E3C
			public string DisplayName
			{
				get
				{
					return this.m_levelDisplayName;
				}
				set
				{
					this.m_levelDisplayName = value;
				}
			}

			// Token: 0x06000618 RID: 1560 RVA: 0x00017C48 File Offset: 0x00015E48
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"LevelEntry(Value=",
					this.m_levelValue,
					", Name=",
					this.m_levelName,
					", DisplayName=",
					this.m_levelDisplayName,
					")"
				});
			}

			// Token: 0x04000263 RID: 611
			private int m_levelValue = -1;

			// Token: 0x04000264 RID: 612
			private string m_levelName = null;

			// Token: 0x04000265 RID: 613
			private string m_levelDisplayName = null;
		}
	}
}
