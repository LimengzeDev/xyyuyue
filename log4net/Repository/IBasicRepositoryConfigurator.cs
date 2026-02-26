using System;
using log4net.Appender;

namespace log4net.Repository
{
	// Token: 0x020000CA RID: 202
	public interface IBasicRepositoryConfigurator
	{
		// Token: 0x060005EB RID: 1515
		void Configure(IAppender appender);

		// Token: 0x060005EC RID: 1516
		void Configure(params IAppender[] appenders);
	}
}
