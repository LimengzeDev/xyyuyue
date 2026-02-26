using System;
using System.ComponentModel;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B7 RID: 183
	public class JPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06000A6C RID: 2668 RVA: 0x0002A817 File Offset: 0x00028A17
		public JPropertyDescriptor(string name) : base(name, null)
		{
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0002A821 File Offset: 0x00028A21
		private static JObject CastInstance(object instance)
		{
			return (JObject)instance;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0002A829 File Offset: 0x00028A29
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0002A82C File Offset: 0x00028A2C
		public override object GetValue(object component)
		{
			JObject jobject = component as JObject;
			if (jobject == null)
			{
				return null;
			}
			return jobject[this.Name];
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0002A845 File Offset: 0x00028A45
		public override void ResetValue(object component)
		{
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0002A848 File Offset: 0x00028A48
		public override void SetValue(object component, object value)
		{
			JObject jobject;
			if ((jobject = (component as JObject)) != null)
			{
				JToken value2 = (value as JToken) ?? new JValue(value);
				jobject[this.Name] = value2;
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0002A87D File Offset: 0x00028A7D
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0002A880 File Offset: 0x00028A80
		public override Type ComponentType
		{
			get
			{
				return typeof(JObject);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0002A88C File Offset: 0x00028A8C
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0002A88F File Offset: 0x00028A8F
		public override Type PropertyType
		{
			get
			{
				return typeof(object);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0002A89B File Offset: 0x00028A9B
		protected override int NameHashCode
		{
			get
			{
				return base.NameHashCode;
			}
		}
	}
}
