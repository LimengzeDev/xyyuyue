using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C9 RID: 201
	internal class FieldMultipleFilter : PathFilter
	{
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0002F199 File Offset: 0x0002D399
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x0002F1A1 File Offset: 0x0002D3A1
		public List<string> Names { get; set; }

		// Token: 0x06000BCC RID: 3020 RVA: 0x0002F1AA File Offset: 0x0002D3AA
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken jtoken in current)
			{
				JObject o;
				if ((o = (jtoken as JObject)) != null)
				{
					foreach (string name in this.Names)
					{
						JToken jtoken2 = o[name];
						if (jtoken2 != null)
						{
							yield return jtoken2;
						}
						if (errorWhenNoMatch)
						{
							throw new JsonException("Property '{0}' does not exist on JObject.".FormatWith(CultureInfo.InvariantCulture, name));
						}
						name = null;
					}
					List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
				}
				else if (errorWhenNoMatch)
				{
					throw new JsonException("Properties {0} not valid on {1}.".FormatWith(CultureInfo.InvariantCulture, string.Join(", ", from n in this.Names
					select "'" + n + "'"), jtoken.GetType().Name));
				}
				o = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
