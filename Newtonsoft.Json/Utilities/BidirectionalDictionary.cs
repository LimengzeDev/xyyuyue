using System;
using System.Collections.Generic;
using System.Globalization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003B RID: 59
	internal class BidirectionalDictionary<TFirst, TSecond>
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x000108DC File Offset: 0x0000EADC
		public BidirectionalDictionary() : this(EqualityComparer<TFirst>.Default, EqualityComparer<TSecond>.Default)
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x000108EE File Offset: 0x0000EAEE
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer) : this(firstEqualityComparer, secondEqualityComparer, "Duplicate item already exists for '{0}'.", "Duplicate item already exists for '{0}'.")
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00010902 File Offset: 0x0000EB02
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage)
		{
			this._firstToSecond = new Dictionary<TFirst, TSecond>(firstEqualityComparer);
			this._secondToFirst = new Dictionary<TSecond, TFirst>(secondEqualityComparer);
			this._duplicateFirstErrorMessage = duplicateFirstErrorMessage;
			this._duplicateSecondErrorMessage = duplicateSecondErrorMessage;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00010934 File Offset: 0x0000EB34
		public void Set(TFirst first, TSecond second)
		{
			TSecond tsecond;
			if (this._firstToSecond.TryGetValue(first, out tsecond) && !tsecond.Equals(second))
			{
				throw new ArgumentException(this._duplicateFirstErrorMessage.FormatWith(CultureInfo.InvariantCulture, first));
			}
			TFirst tfirst;
			if (this._secondToFirst.TryGetValue(second, out tfirst) && !tfirst.Equals(first))
			{
				throw new ArgumentException(this._duplicateSecondErrorMessage.FormatWith(CultureInfo.InvariantCulture, second));
			}
			this._firstToSecond.Add(first, second);
			this._secondToFirst.Add(second, first);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000109DD File Offset: 0x0000EBDD
		public bool TryGetByFirst(TFirst first, out TSecond second)
		{
			return this._firstToSecond.TryGetValue(first, out second);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000109EC File Offset: 0x0000EBEC
		public bool TryGetBySecond(TSecond second, out TFirst first)
		{
			return this._secondToFirst.TryGetValue(second, out first);
		}

		// Token: 0x0400014E RID: 334
		private readonly IDictionary<TFirst, TSecond> _firstToSecond;

		// Token: 0x0400014F RID: 335
		private readonly IDictionary<TSecond, TFirst> _secondToFirst;

		// Token: 0x04000150 RID: 336
		private readonly string _duplicateFirstErrorMessage;

		// Token: 0x04000151 RID: 337
		private readonly string _duplicateSecondErrorMessage;
	}
}
