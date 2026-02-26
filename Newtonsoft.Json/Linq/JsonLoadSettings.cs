using System;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000BA RID: 186
	public class JsonLoadSettings
	{
		// Token: 0x06000A90 RID: 2704 RVA: 0x0002ACF8 File Offset: 0x00028EF8
		public JsonLoadSettings()
		{
			this._lineInfoHandling = LineInfoHandling.Load;
			this._commentHandling = CommentHandling.Ignore;
			this._duplicatePropertyNameHandling = DuplicatePropertyNameHandling.Replace;
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0002AD15 File Offset: 0x00028F15
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0002AD1D File Offset: 0x00028F1D
		public CommentHandling CommentHandling
		{
			get
			{
				return this._commentHandling;
			}
			set
			{
				if (value < CommentHandling.Ignore || value > CommentHandling.Load)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._commentHandling = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x0002AD39 File Offset: 0x00028F39
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x0002AD41 File Offset: 0x00028F41
		public LineInfoHandling LineInfoHandling
		{
			get
			{
				return this._lineInfoHandling;
			}
			set
			{
				if (value < LineInfoHandling.Ignore || value > LineInfoHandling.Load)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._lineInfoHandling = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x0002AD5D File Offset: 0x00028F5D
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x0002AD65 File Offset: 0x00028F65
		public DuplicatePropertyNameHandling DuplicatePropertyNameHandling
		{
			get
			{
				return this._duplicatePropertyNameHandling;
			}
			set
			{
				if (value < DuplicatePropertyNameHandling.Ignore || value > DuplicatePropertyNameHandling.Error)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._duplicatePropertyNameHandling = value;
			}
		}

		// Token: 0x04000368 RID: 872
		private CommentHandling _commentHandling;

		// Token: 0x04000369 RID: 873
		private LineInfoHandling _lineInfoHandling;

		// Token: 0x0400036A RID: 874
		private DuplicatePropertyNameHandling _duplicatePropertyNameHandling;
	}
}
