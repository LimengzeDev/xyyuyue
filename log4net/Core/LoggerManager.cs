using System;
using System.Reflection;
using System.Security;
using System.Text;
using log4net.Repository;
using log4net.Repository.Hierarchy;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x0200006B RID: 107
	public sealed class LoggerManager
	{
		// Token: 0x06000376 RID: 886 RVA: 0x0000F3C5 File Offset: 0x0000D5C5
		private LoggerManager()
		{
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000F3D0 File Offset: 0x0000D5D0
		static LoggerManager()
		{
			try
			{
				LoggerManager.RegisterAppDomainEvents();
			}
			catch (SecurityException)
			{
				LogLog.Debug(LoggerManager.declaringType, "Security Exception (ControlAppDomain LinkDemand) while trying to register Shutdown handler with the AppDomain. LoggerManager.Shutdown() will not be called automatically when the AppDomain exits. It must be called programmatically.");
			}
			LogLog.Debug(LoggerManager.declaringType, LoggerManager.GetVersionInfo());
			string appSetting = SystemInfo.GetAppSetting("log4net.RepositorySelector");
			if (appSetting != null && appSetting.Length > 0)
			{
				Type type = null;
				try
				{
					type = SystemInfo.GetTypeFromString(appSetting, false, true);
				}
				catch (Exception exception)
				{
					LogLog.Error(LoggerManager.declaringType, "Exception while resolving RepositorySelector Type [" + appSetting + "]", exception);
				}
				if (type != null)
				{
					object obj = null;
					try
					{
						obj = Activator.CreateInstance(type);
					}
					catch (Exception exception)
					{
						LogLog.Error(LoggerManager.declaringType, "Exception while creating RepositorySelector [" + type.FullName + "]", exception);
					}
					if (obj != null && obj is IRepositorySelector)
					{
						LoggerManager.s_repositorySelector = (IRepositorySelector)obj;
					}
					else
					{
						LogLog.Error(LoggerManager.declaringType, "RepositorySelector Type [" + type.FullName + "] is not an IRepositorySelector");
					}
				}
			}
			if (LoggerManager.s_repositorySelector == null)
			{
				LoggerManager.s_repositorySelector = new DefaultRepositorySelector(typeof(Hierarchy));
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000F558 File Offset: 0x0000D758
		private static void RegisterAppDomainEvents()
		{
			AppDomain.CurrentDomain.ProcessExit += LoggerManager.OnProcessExit;
			AppDomain.CurrentDomain.DomainUnload += LoggerManager.OnDomainUnload;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000F58C File Offset: 0x0000D78C
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000F5BC File Offset: 0x0000D7BC
		public static ILoggerRepository GetRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000F628 File Offset: 0x0000D828
		public static ILogger Exists(string repository, string name)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).Exists(name);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000F67C File Offset: 0x0000D87C
		public static ILogger Exists(Assembly repositoryAssembly, string name)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).Exists(name);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000F6D0 File Offset: 0x0000D8D0
		public static ILogger[] GetCurrentLoggers(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetCurrentLoggers();
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000F70C File Offset: 0x0000D90C
		public static ILogger[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetCurrentLoggers();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000F748 File Offset: 0x0000D948
		public static ILogger GetLogger(string repository, string name)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetLogger(name);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000F79C File Offset: 0x0000D99C
		public static ILogger GetLogger(Assembly repositoryAssembly, string name)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetLogger(name);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		public static ILogger GetLogger(string repository, Type type)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetLogger(type.FullName);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000F84C File Offset: 0x0000DA4C
		public static ILogger GetLogger(Assembly repositoryAssembly, Type type)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetLogger(type.FullName);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		public static void Shutdown()
		{
			foreach (ILoggerRepository loggerRepository in LoggerManager.GetAllRepositories())
			{
				loggerRepository.Shutdown();
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000F8DC File Offset: 0x0000DADC
		public static void ShutdownRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			LoggerManager.RepositorySelector.GetRepository(repository).Shutdown();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000F914 File Offset: 0x0000DB14
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).Shutdown();
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000F950 File Offset: 0x0000DB50
		public static void ResetConfiguration(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			LoggerManager.RepositorySelector.GetRepository(repository).ResetConfiguration();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000F988 File Offset: 0x0000DB88
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).ResetConfiguration();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000F9DC File Offset: 0x0000DBDC
		public static ILoggerRepository CreateRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repository, null);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000FA14 File Offset: 0x0000DC14
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000FA30 File Offset: 0x0000DC30
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (repositoryType == null)
			{
				throw new ArgumentNullException("repositoryType");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repository, repositoryType);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000FA80 File Offset: 0x0000DC80
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000FA9C File Offset: 0x0000DC9C
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (repositoryType == null)
			{
				throw new ArgumentNullException("repositoryType");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.RepositorySelector.GetAllRepositories();
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0000FB0C File Offset: 0x0000DD0C
		// (set) Token: 0x06000392 RID: 914 RVA: 0x0000FB23 File Offset: 0x0000DD23
		public static IRepositorySelector RepositorySelector
		{
			get
			{
				return LoggerManager.s_repositorySelector;
			}
			set
			{
				LoggerManager.s_repositorySelector = value;
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000FB2C File Offset: 0x0000DD2C
		private static string GetVersionInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			stringBuilder.Append("log4net assembly [").Append(executingAssembly.FullName).Append("]. ");
			stringBuilder.Append("Loaded from [").Append(SystemInfo.AssemblyLocationInfo(executingAssembly)).Append("]. ");
			stringBuilder.Append("(.NET Runtime [").Append(Environment.Version.ToString()).Append("]");
			stringBuilder.Append(" on ").Append(Environment.OSVersion.ToString());
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000FBDE File Offset: 0x0000DDDE
		private static void OnDomainUnload(object sender, EventArgs e)
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000FBE7 File Offset: 0x0000DDE7
		private static void OnProcessExit(object sender, EventArgs e)
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x04000196 RID: 406
		private static readonly Type declaringType = typeof(LoggerManager);

		// Token: 0x04000197 RID: 407
		private static IRepositorySelector s_repositorySelector;
	}
}
