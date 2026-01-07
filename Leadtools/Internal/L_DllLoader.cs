using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Leadtools.Internal
{
	// Token: 0x020002F9 RID: 761
	internal class L_DllLoader<T>
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0001E564 File Offset: 0x0001D964
		public T TheObject
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0001E578 File Offset: 0x0001D978
		public unsafe int Load(char* A_1, char* A_2, char* A_3)
		{
			int num = this.a;
			if (num > 0)
			{
				this.a = num + 1;
				int result;
				if (this.a != null && this.a)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
				return result;
			}
			if (this.a != null && this.a)
			{
				return 0;
			}
			try
			{
				string fullName = Assembly.GetExecutingAssembly().FullName;
				string text = new string((char*)A_2);
				if (text.EndsWith(".dll", StringComparison.InvariantCultureIgnoreCase))
				{
					text = Path.ChangeExtension(text, null);
				}
				string assemblyString = fullName.Replace("Leadtools", text);
				this.a = Assembly.Load(assemblyString);
			}
			catch (FileNotFoundException)
			{
				return 0;
			}
			this.a = (T)((object)this.a.CreateInstance(new string((char*)A_3)));
			if (this.a == null)
			{
				this.a = false;
				this.a = null;
				return 0;
			}
			this.a = true;
			this.a++;
			return 1;
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0001E6D0 File Offset: 0x0001DAD0
		public void Load()
		{
			this.a++;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0001E67C File Offset: 0x0001DA7C
		public unsafe int LoadWithPath(char* A_1, char* A_2, char* A_3)
		{
			return this.Load(A_1, A_2, A_3);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0001E694 File Offset: 0x0001DA94
		public unsafe int LoadWithPath(HINSTANCE__* A_1, char* A_2, char* A_3, char* A_4)
		{
			return this.Load(A_2, A_3, A_4);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0001E6AC File Offset: 0x0001DAAC
		public int IsLoaded()
		{
			int result;
			if (this.a != null && this.a)
			{
				result = 1;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0001E6EC File Offset: 0x0001DAEC
		public void Unload()
		{
			int num = this.a - 1;
			this.a = num;
			if (num == 0)
			{
				this.a = null;
				this.a = false;
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0001E71C File Offset: 0x0001DB1C
		public int GetErrorIfMissing()
		{
			return this.b;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0001E730 File Offset: 0x0001DB30
		public void SetErrorIfMissing(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00098E78 File Offset: 0x00098278
		public unsafe int AddFunction(sbyte* A_1)
		{
			return 1;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0001E6AC File Offset: 0x0001DAAC
		public unsafe int IsFunctionOk(sbyte* A_1)
		{
			int result;
			if (this.a != null && this.a)
			{
				result = 1;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0001E744 File Offset: 0x0001DB44
		public unsafe IntPtr GetFunction(sbyte* A_1)
		{
			IntPtr result;
			if (this.a != null && this.a)
			{
				IntPtr intPtr = new IntPtr(1);
				result = intPtr;
			}
			else
			{
				result = IntPtr.Zero;
			}
			return result;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0001E774 File Offset: 0x0001DB74
		public unsafe HINSTANCE__* GetHInstance()
		{
			Assembly assembly = this.a;
			if (assembly == null || !this.a)
			{
				return null;
			}
			Module[] modules = assembly.GetModules();
			if (modules.Length < 1)
			{
				return null;
			}
			return (HINSTANCE__*)Marshal.GetHINSTANCE(modules[0]).ToPointer();
		}

		// Token: 0x04000B72 RID: 2930
		private Assembly a;

		// Token: 0x04000B73 RID: 2931
		private T a;

		// Token: 0x04000B74 RID: 2932
		private bool a;

		// Token: 0x04000B75 RID: 2933
		private int a;

		// Token: 0x04000B76 RID: 2934
		private int b;
	}
}
