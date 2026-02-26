using System;
using System.Collections;
using System.Reflection;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000057 RID: 87
	public class CompactRepositorySelector : IRepositorySelector
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060002CD RID: 717 RVA: 0x0000C768 File Offset: 0x0000A968
		// (remove) Token: 0x060002CE RID: 718 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		private event LoggerRepositoryCreationEventHandler m_loggerRepositoryCreatedEvent;

		// Token: 0x060002CF RID: 719 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		public CompactRepositorySelector(Type defaultRepositoryType)
		{
			if (defaultRepositoryType == null)
			{
				throw new ArgumentNullException("defaultRepositoryType");
			}
			if (!typeof(ILoggerRepository).IsAssignableFrom(defaultRepositoryType))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("defaultRepositoryType", defaultRepositoryType, "Parameter: defaultRepositoryType, Value: [" + defaultRepositoryType + "] out of range. Argument must implement the ILoggerRepository interface");
			}
			this.m_defaultRepositoryType = defaultRepositoryType;
			LogLog.Debug(CompactRepositorySelector.declaringType, "defaultRepositoryType [" + this.m_defaultRepositoryType + "]");
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000C874 File Offset: 0x0000AA74
		public ILoggerRepository GetRepository(Assembly assembly)
		{
			return this.CreateRepository(assembly, this.m_defaultRepositoryType);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000C894 File Offset: 0x0000AA94
		public ILoggerRepository GetRepository(string repositoryName)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository == null)
				{
					throw new LogException("Repository [" + repositoryName + "] is NOT defined.");
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000C924 File Offset: 0x0000AB24
		public ILoggerRepository CreateRepository(Assembly assembly, Type repositoryType)
		{
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap["log4net-default-repository"] as ILoggerRepository;
				if (loggerRepository == null)
				{
					loggerRepository = this.CreateRepository("log4net-default-repository", repositoryType);
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		public ILoggerRepository CreateRepository(string repositoryName, Type repositoryType)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository != null)
				{
					throw new LogException("Repository [" + repositoryName + "] is already defined. Repositories cannot be redefined.");
				}
				LogLog.Debug(CompactRepositorySelector.declaringType, string.Concat(new object[]
				{
					"Creating repository [",
					repositoryName,
					"] using type [",
					repositoryType,
					"]"
				}));
				loggerRepository = (ILoggerRepository)Activator.CreateInstance(repositoryType);
				loggerRepository.Name = repositoryName;
				this.m_name2repositoryMap[repositoryName] = loggerRepository;
				this.OnLoggerRepositoryCreatedEvent(loggerRepository);
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		public bool ExistsRepository(string repositoryName)
		{
			bool result;
			lock (this)
			{
				result = this.m_name2repositoryMap.ContainsKey(repositoryName);
			}
			return result;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000CB14 File Offset: 0x0000AD14
		public ILoggerRepository[] GetAllRepositories()
		{
			ILoggerRepository[] result;
			lock (this)
			{
				ICollection values = this.m_name2repositoryMap.Values;
				ILoggerRepository[] array = new ILoggerRepository[values.Count];
				values.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060002D6 RID: 726 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		// (remove) Token: 0x060002D7 RID: 727 RVA: 0x0000CB87 File Offset: 0x0000AD87
		public event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent
		{
			add
			{
				this.m_loggerRepositoryCreatedEvent += value;
			}
			remove
			{
				this.m_loggerRepositoryCreatedEvent -= value;
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000CB94 File Offset: 0x0000AD94
		protected virtual void OnLoggerRepositoryCreatedEvent(ILoggerRepository repository)
		{
			LoggerRepositoryCreationEventHandler loggerRepositoryCreatedEvent = this.m_loggerRepositoryCreatedEvent;
			if (loggerRepositoryCreatedEvent != null)
			{
				loggerRepositoryCreatedEvent(this, new LoggerRepositoryCreationEventArgs(repository));
			}
		}

		// Token: 0x04000156 RID: 342
		private const string DefaultRepositoryName = "log4net-default-repository";

		// Token: 0x04000157 RID: 343
		private readonly Hashtable m_name2repositoryMap = new Hashtable();

		// Token: 0x04000158 RID: 344
		private readonly Type m_defaultRepositoryType;

		// Token: 0x0400015A RID: 346
		private static readonly Type declaringType = typeof(CompactRepositorySelector);
	}
}
