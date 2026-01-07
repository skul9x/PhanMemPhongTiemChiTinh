using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x02000022 RID: 34
	public class UnloadCommand : CoreCommand
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00002D2C File Offset: 0x00000F2C
		public UnloadCommand(string coreName, UnloadCommand.Delete delete)
		{
			if (string.IsNullOrEmpty(coreName))
			{
				throw new ArgumentException("Core Name must be specified.", "coreName");
			}
			base.AddParameter("action", "UNLOAD");
			base.AddParameter("core", coreName);
			if (delete != null)
			{
				string key = delete.Match<string>(() => "deleteIndex", () => "deleteDataDir", () => "deleteInstanceDir");
				base.AddParameter(key, true.ToString().ToLower());
			}
		}

		// Token: 0x02000023 RID: 35
		public sealed class Delete : IEquatable<UnloadCommand.Delete>
		{
			// Token: 0x06000053 RID: 83 RVA: 0x00002E07 File Offset: 0x00001007
			private Delete(int tag)
			{
				this.tag = tag;
			}

			// Token: 0x06000054 RID: 84 RVA: 0x00002E1C File Offset: 0x0000101C
			public bool Equals(UnloadCommand.Delete other)
			{
				return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || this.tag == other.tag);
			}

			// Token: 0x06000055 RID: 85 RVA: 0x00002E60 File Offset: 0x00001060
			public override bool Equals(object obj)
			{
				return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (obj is UnloadCommand.Delete && this.Equals((UnloadCommand.Delete)obj)));
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00002EB0 File Offset: 0x000010B0
			public override int GetHashCode()
			{
				return this.tag;
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00002EC8 File Offset: 0x000010C8
			public static bool operator ==(UnloadCommand.Delete left, UnloadCommand.Delete right)
			{
				return object.Equals(left, right);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00002EE4 File Offset: 0x000010E4
			public static bool operator !=(UnloadCommand.Delete left, UnloadCommand.Delete right)
			{
				return !object.Equals(left, right);
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00002F00 File Offset: 0x00001100
			public T Match<T>(Func<T> index, Func<T> data, Func<T> instance)
			{
				T result;
				if (this.tag == 0)
				{
					result = index();
				}
				else if (this.tag == 1)
				{
					result = data();
				}
				else
				{
					if (this.tag != 2)
					{
						throw new Exception("Invalid delete tag " + this.tag);
					}
					result = instance();
				}
				return result;
			}

			// Token: 0x0400001A RID: 26
			private const int IndexTag = 0;

			// Token: 0x0400001B RID: 27
			private const int DataTag = 1;

			// Token: 0x0400001C RID: 28
			private const int InstanceTag = 2;

			// Token: 0x0400001D RID: 29
			private readonly int tag;

			// Token: 0x0400001E RID: 30
			public static readonly UnloadCommand.Delete Index = new UnloadCommand.Delete(0);

			// Token: 0x0400001F RID: 31
			public static readonly UnloadCommand.Delete Data = new UnloadCommand.Delete(1);

			// Token: 0x04000020 RID: 32
			public static readonly UnloadCommand.Delete Instance = new UnloadCommand.Delete(2);
		}
	}
}
