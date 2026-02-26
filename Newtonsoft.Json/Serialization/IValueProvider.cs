using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200007B RID: 123
	public interface IValueProvider
	{
		// Token: 0x06000671 RID: 1649
		void SetValue(object target, object value);

		// Token: 0x06000672 RID: 1650
		object GetValue(object target);
	}
}
