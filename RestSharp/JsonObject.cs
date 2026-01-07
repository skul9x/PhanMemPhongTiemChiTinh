using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;

namespace RestSharp
{
	// Token: 0x02000054 RID: 84
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonObject : DynamicObject, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x0000D977 File Offset: 0x0000BB77
		public JsonObject()
		{
			this._members = new Dictionary<string, object>();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000D98A File Offset: 0x0000BB8A
		public JsonObject(IEqualityComparer<string> comparer)
		{
			this._members = new Dictionary<string, object>(comparer);
		}

		// Token: 0x1700014E RID: 334
		public object this[int index]
		{
			get
			{
				return JsonObject.GetAtIndex(this._members, index);
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000D9AC File Offset: 0x0000BBAC
		internal static object GetAtIndex(IDictionary<string, object> obj, int index)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (index >= obj.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int num = 0;
			foreach (KeyValuePair<string, object> keyValuePair in obj)
			{
				if (num++ == index)
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000DA28 File Offset: 0x0000BC28
		public void Add(string key, object value)
		{
			this._members.Add(key, value);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000DA37 File Offset: 0x0000BC37
		public bool ContainsKey(string key)
		{
			return this._members.ContainsKey(key);
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000DA45 File Offset: 0x0000BC45
		public ICollection<string> Keys
		{
			get
			{
				return this._members.Keys;
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000DA52 File Offset: 0x0000BC52
		public bool Remove(string key)
		{
			return this._members.Remove(key);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000DA60 File Offset: 0x0000BC60
		public bool TryGetValue(string key, out object value)
		{
			return this._members.TryGetValue(key, out value);
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0000DA6F File Offset: 0x0000BC6F
		public ICollection<object> Values
		{
			get
			{
				return this._members.Values;
			}
		}

		// Token: 0x17000151 RID: 337
		public object this[string key]
		{
			get
			{
				return this._members[key];
			}
			set
			{
				this._members[key] = value;
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000DA99 File Offset: 0x0000BC99
		public void Add(KeyValuePair<string, object> item)
		{
			this._members.Add(item.Key, item.Value);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		public void Clear()
		{
			this._members.Clear();
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000DAC1 File Offset: 0x0000BCC1
		public bool Contains(KeyValuePair<string, object> item)
		{
			return this._members.ContainsKey(item.Key) && this._members[item.Key] == item.Value;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000DAF4 File Offset: 0x0000BCF4
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = this.Count;
			foreach (KeyValuePair<string, object> keyValuePair in this)
			{
				array[arrayIndex++] = keyValuePair;
				if (--num <= 0)
				{
					break;
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0000DB68 File Offset: 0x0000BD68
		public int Count
		{
			get
			{
				return this._members.Count;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0000DB75 File Offset: 0x0000BD75
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0000DB78 File Offset: 0x0000BD78
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this._members.Remove(item.Key);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0000DB8C File Offset: 0x0000BD8C
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0000DB9E File Offset: 0x0000BD9E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		public override string ToString()
		{
			return SimpleJson.SerializeObject(this);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0000DBB8 File Offset: 0x0000BDB8
		public override bool TryConvert(ConvertBinder binder, out object result)
		{
			if (binder == null)
			{
				throw new ArgumentNullException("binder");
			}
			Type type = binder.Type;
			if (type == typeof(IEnumerable) || type == typeof(IEnumerable<KeyValuePair<string, object>>) || type == typeof(IDictionary<string, object>) || type == typeof(IDictionary))
			{
				result = this;
				return true;
			}
			return base.TryConvert(binder, out result);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0000DC2F File Offset: 0x0000BE2F
		public override bool TryDeleteMember(DeleteMemberBinder binder)
		{
			if (binder == null)
			{
				throw new ArgumentNullException("binder");
			}
			return this._members.Remove(binder.Name);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0000DC50 File Offset: 0x0000BE50
		public override bool TryGetIndex(GetIndexBinder binder, object[] indexes, out object result)
		{
			if (indexes == null)
			{
				throw new ArgumentNullException("indexes");
			}
			if (indexes.Length == 1)
			{
				result = ((IDictionary<string, object>)this)[(string)indexes[0]];
				return true;
			}
			result = null;
			return true;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		public override bool TryGetMember(GetMemberBinder binder, out object result)
		{
			object obj;
			if (this._members.TryGetValue(binder.Name, out obj))
			{
				result = obj;
				return true;
			}
			result = null;
			return true;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000DCA7 File Offset: 0x0000BEA7
		public override bool TrySetIndex(SetIndexBinder binder, object[] indexes, object value)
		{
			if (indexes == null)
			{
				throw new ArgumentNullException("indexes");
			}
			if (indexes.Length == 1)
			{
				((IDictionary<string, object>)this)[(string)indexes[0]] = value;
				return true;
			}
			return base.TrySetIndex(binder, indexes, value);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000DCD7 File Offset: 0x0000BED7
		public override bool TrySetMember(SetMemberBinder binder, object value)
		{
			if (binder == null)
			{
				throw new ArgumentNullException("binder");
			}
			this._members[binder.Name] = value;
			return true;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000DE84 File Offset: 0x0000C084
		public override IEnumerable<string> GetDynamicMemberNames()
		{
			foreach (string key in this.Keys)
			{
				yield return key;
			}
			yield break;
		}

		// Token: 0x04000176 RID: 374
		private readonly Dictionary<string, object> _members;
	}
}
