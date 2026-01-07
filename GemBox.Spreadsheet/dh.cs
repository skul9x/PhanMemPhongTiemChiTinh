using System;
using System.Collections;
using System.Text;

// Token: 0x020000EF RID: 239
internal class dh
{
	// Token: 0x06000821 RID: 2081 RVA: 0x0003AF53 File Offset: 0x00039F53
	public string d()
	{
		return this.c;
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x0003AF5B File Offset: 0x00039F5B
	public int b()
	{
		return this.d;
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x0003AF63 File Offset: 0x00039F63
	public bool f()
	{
		return this.c.Length == this.d + 1;
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x0003AF7A File Offset: 0x00039F7A
	public dh(string A_0)
	{
		this.c = A_0;
		this.d = -1;
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x0003AF90 File Offset: 0x00039F90
	public void c()
	{
		while (!this.f() && this.e() == ' ')
		{
			this.a();
		}
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x0003AFAD File Offset: 0x00039FAD
	public char a(char A_0, bool A_1)
	{
		if (A_1)
		{
			this.c();
		}
		if (this.e() != A_0)
		{
			return '@';
		}
		return this.a();
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x0003AFCA File Offset: 0x00039FCA
	public char a()
	{
		if (this.f())
		{
			return '@';
		}
		this.d++;
		return this.c[this.d];
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x0003AFF6 File Offset: 0x00039FF6
	public char e()
	{
		if (!this.f())
		{
			return this.c[this.d + 1];
		}
		return '@';
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x0003B016 File Offset: 0x0003A016
	public char a(int A_0)
	{
		if (this.d + 1 + A_0 < this.c.Length)
		{
			return this.c[this.d + 1 + A_0];
		}
		return '@';
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x0003B048 File Offset: 0x0003A048
	public string a(char A_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (this.e() != A_0 && !this.f())
		{
			stringBuilder.Append(this.a());
		}
		this.c();
		return stringBuilder.ToString();
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x0003B088 File Offset: 0x0003A088
	public string a(char[] A_0)
	{
		ArrayList arrayList = new ArrayList(A_0);
		StringBuilder stringBuilder = new StringBuilder();
		while (!this.f() && !arrayList.Contains(this.e()))
		{
			stringBuilder.Append(this.a());
		}
		this.c();
		return stringBuilder.ToString();
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x0003B0D8 File Offset: 0x0003A0D8
	public string a(bool A_0)
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		char c = this.e();
		bool flag2 = c == '.';
		if (char.IsLetter(c))
		{
			do
			{
				stringBuilder.Append(c);
				this.a();
				c = this.e();
			}
			while (char.IsLetterOrDigit(this.e()) || this.e() == '_');
		}
		else if ((char.IsDigit(c) || flag2) && !flag)
		{
			do
			{
				stringBuilder.Append(c);
				this.a();
				c = this.e();
				if (c == '.' && flag2)
				{
					break;
				}
				flag2 = (c == '.');
			}
			while (char.IsDigit(c) || flag2);
		}
		else if (c == '\'')
		{
			this.a();
			for (c = this.e(); c != '\''; c = this.e())
			{
				stringBuilder.Append(c);
				this.a();
			}
			this.a();
		}
		if (A_0)
		{
			this.c();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000571 RID: 1393
	public const char a = '@';

	// Token: 0x04000572 RID: 1394
	public const int b = -2147483648;

	// Token: 0x04000573 RID: 1395
	private string c;

	// Token: 0x04000574 RID: 1396
	private int d;
}
