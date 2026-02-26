using System;
using System.Collections;
using System.Reflection;
using log4net.Appender;
using log4net.Layout;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000049 RID: 73
	public sealed class BasicConfigurator
	{
		// Token: 0x06000270 RID: 624 RVA: 0x0000ADE2 File Offset: 0x00008FE2
		private BasicConfigurator()
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		public static ICollection Configure()
		{
			return BasicConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000AE14 File Offset: 0x00009014
		public static ICollection Configure(IAppender appender)
		{
			return BasicConfigurator.Configure(new IAppender[]
			{
				appender
			});
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000AE38 File Offset: 0x00009038
		public static ICollection Configure(params IAppender[] appenders)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				BasicConfigurator.InternalConfigure(repository, appenders);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000AE9C File Offset: 0x0000909C
		public static ICollection Configure(ILoggerRepository repository)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				PatternLayout patternLayout = new PatternLayout();
				patternLayout.ConversionPattern = "%timestamp [%thread] %level %logger %ndc - %message%newline";
				patternLayout.ActivateOptions();
				ConsoleAppender consoleAppender = new ConsoleAppender();
				consoleAppender.Layout = patternLayout;
				consoleAppender.ActivateOptions();
				BasicConfigurator.InternalConfigure(repository, new IAppender[]
				{
					consoleAppender
				});
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000AF34 File Offset: 0x00009134
		public static ICollection Configure(ILoggerRepository repository, IAppender appender)
		{
			return BasicConfigurator.Configure(repository, new IAppender[]
			{
				appender
			});
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000AF58 File Offset: 0x00009158
		public static ICollection Configure(ILoggerRepository repository, params IAppender[] appenders)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				BasicConfigurator.InternalConfigure(repository, appenders);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000AFB0 File Offset: 0x000091B0
		private static void InternalConfigure(ILoggerRepository repository, params IAppender[] appenders)
		{
			IBasicRepositoryConfigurator basicRepositoryConfigurator = repository as IBasicRepositoryConfigurator;
			if (basicRepositoryConfigurator != null)
			{
				basicRepositoryConfigurator.Configure(appenders);
			}
			else
			{
				LogLog.Warn(BasicConfigurator.declaringType, "BasicConfigurator: Repository [" + repository + "] does not support the BasicConfigurator");
			}
		}

		// Token: 0x04000143 RID: 323
		private static readonly Type declaringType = typeof(BasicConfigurator);
	}
}
