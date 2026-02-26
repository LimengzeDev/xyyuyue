using System;

namespace log4net.Core
{
	// Token: 0x0200005B RID: 91
	public class ExceptionEvaluator : ITriggeringEventEvaluator
	{
		// Token: 0x060002EE RID: 750 RVA: 0x0000DB99 File Offset: 0x0000BD99
		public ExceptionEvaluator()
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
		public ExceptionEvaluator(Type exType, bool triggerOnSubClass)
		{
			if (exType == null)
			{
				throw new ArgumentNullException("exType");
			}
			this.m_type = exType;
			this.m_triggerOnSubclass = triggerOnSubClass;
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000DBFC File Offset: 0x0000BDFC
		public Type ExceptionType
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000DC08 File Offset: 0x0000BE08
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000DC20 File Offset: 0x0000BE20
		public bool TriggerOnSubclass
		{
			get
			{
				return this.m_triggerOnSubclass;
			}
			set
			{
				this.m_triggerOnSubclass = value;
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			bool result;
			if (this.m_triggerOnSubclass && loggingEvent.ExceptionObject != null)
			{
				Type type = loggingEvent.ExceptionObject.GetType();
				result = (type == this.m_type || type.IsSubclassOf(this.m_type));
			}
			else
			{
				result = (!this.m_triggerOnSubclass && loggingEvent.ExceptionObject != null && loggingEvent.ExceptionObject.GetType() == this.m_type);
			}
			return result;
		}

		// Token: 0x0400016A RID: 362
		private Type m_type;

		// Token: 0x0400016B RID: 363
		private bool m_triggerOnSubclass;
	}
}
