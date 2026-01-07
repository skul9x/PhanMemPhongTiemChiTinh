using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065D RID: 1629
	[Serializable]
	public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
	{
		// Token: 0x06005001 RID: 20481 RVA: 0x00114AFB File Offset: 0x00112CFB
		public ModelStateDictionary()
		{
		}

		// Token: 0x06005002 RID: 20482 RVA: 0x00114B14 File Offset: 0x00112D14
		public ModelStateDictionary(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this._innerDictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x06005003 RID: 20483 RVA: 0x00114B94 File Offset: 0x00112D94
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x00114BA1 File Offset: 0x00112DA1
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).IsReadOnly;
			}
		}

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06005005 RID: 20485 RVA: 0x00114BAE File Offset: 0x00112DAE
		public bool IsValid
		{
			get
			{
				return this.Values.All((ModelState modelState) => modelState.Errors.Count == 0);
			}
		}

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x00114BDA File Offset: 0x00112DDA
		public ICollection<string> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		// Token: 0x1700171D RID: 5917
		public ModelState this[string key]
		{
			get
			{
				ModelState result;
				this._innerDictionary.TryGetValue(key, out result);
				return result;
			}
			set
			{
				this._innerDictionary[key] = value;
			}
		}

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06005009 RID: 20489 RVA: 0x00114C14 File Offset: 0x00112E14
		public ICollection<ModelState> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x00114C21 File Offset: 0x00112E21
		public void Add(KeyValuePair<string, ModelState> item)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Add(item);
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x00114C2F File Offset: 0x00112E2F
		public void Add(string key, ModelState value)
		{
			this._innerDictionary.Add(key, value);
		}

		// Token: 0x0600500C RID: 20492 RVA: 0x00114C3E File Offset: 0x00112E3E
		public void AddModelError(string key, Exception exception)
		{
			this.GetModelStateForKey(key).Errors.Add(exception);
		}

		// Token: 0x0600500D RID: 20493 RVA: 0x00114C52 File Offset: 0x00112E52
		public void AddModelError(string key, string errorMessage)
		{
			this.GetModelStateForKey(key).Errors.Add(errorMessage);
		}

		// Token: 0x0600500E RID: 20494 RVA: 0x00114C66 File Offset: 0x00112E66
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		// Token: 0x0600500F RID: 20495 RVA: 0x00114C73 File Offset: 0x00112E73
		public bool Contains(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Contains(item);
		}

		// Token: 0x06005010 RID: 20496 RVA: 0x00114C81 File Offset: 0x00112E81
		public bool ContainsKey(string key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		// Token: 0x06005011 RID: 20497 RVA: 0x00114C8F File Offset: 0x00112E8F
		public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x06005012 RID: 20498 RVA: 0x00114C9E File Offset: 0x00112E9E
		public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06005013 RID: 20499 RVA: 0x00114CB0 File Offset: 0x00112EB0
		private ModelState GetModelStateForKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ModelState modelState;
			if (!this.TryGetValue(key, out modelState))
			{
				modelState = new ModelState();
				this[key] = modelState;
			}
			return modelState;
		}

		// Token: 0x06005014 RID: 20500 RVA: 0x00114CE5 File Offset: 0x00112EE5
		public bool IsValidField(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return DictionaryHelpers.FindKeysWithPrefix<ModelState>(this, key).All((KeyValuePair<string, ModelState> entry) => entry.Value.Errors.Count == 0);
		}

		// Token: 0x06005015 RID: 20501 RVA: 0x00114D20 File Offset: 0x00112F20
		public void Merge(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x06005016 RID: 20502 RVA: 0x00114D7C File Offset: 0x00112F7C
		public bool Remove(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Remove(item);
		}

		// Token: 0x06005017 RID: 20503 RVA: 0x00114D8A File Offset: 0x00112F8A
		public bool Remove(string key)
		{
			return this._innerDictionary.Remove(key);
		}

		// Token: 0x06005018 RID: 20504 RVA: 0x00114D98 File Offset: 0x00112F98
		public void SetModelValue(string key, ValueProviderResult value)
		{
			this.GetModelStateForKey(key).Value = value;
		}

		// Token: 0x06005019 RID: 20505 RVA: 0x00114DA7 File Offset: 0x00112FA7
		public bool TryGetValue(string key, out ModelState value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x0600501A RID: 20506 RVA: 0x00114DB6 File Offset: 0x00112FB6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04002AAE RID: 10926
		private readonly Dictionary<string, ModelState> _innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
	}
}
