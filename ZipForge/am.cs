using System;
using System.Collections;
using ComponentAce.Encryption;

// Token: 0x02000052 RID: 82
internal class am : TProtection
{
	// Token: 0x06000312 RID: 786 RVA: 0x00011DBE File Offset: 0x00010DBE
	public virtual void f()
	{
		this.a(true);
	}

	// Token: 0x06000313 RID: 787 RVA: 0x00011DC7 File Offset: 0x00010DC7
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
	}

	// Token: 0x06000314 RID: 788 RVA: 0x00011DC9 File Offset: 0x00010DC9
	protected void a(bool A_0)
	{
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00011DCB File Offset: 0x00010DCB
	public virtual void b()
	{
		this.a(false);
	}

	// Token: 0x06000316 RID: 790 RVA: 0x00011DD4 File Offset: 0x00010DD4
	public virtual byte[] c()
	{
		return DecUtil.GetTestVector();
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00011DDC File Offset: 0x00010DDC
	public virtual int e()
	{
		return 0;
	}

	// Token: 0x06000318 RID: 792 RVA: 0x00011DEC File Offset: 0x00010DEC
	public virtual byte[] d()
	{
		return DecUtil.GetTestVector();
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00011DF3 File Offset: 0x00010DF3
	public static string a(byte[] A_0, int A_1, TProtection A_2, int A_3)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00011DFA File Offset: 0x00010DFA
	public static bool a()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00011E01 File Offset: 0x00010E01
	protected virtual void b(TPAction A_0)
	{
		this.f();
		if (A_0 == TPAction.paWipe)
		{
			throw new NotImplementedException();
		}
		base.CodeInit(A_0);
	}

	// Token: 0x0600031C RID: 796 RVA: 0x00011E1A File Offset: 0x00010E1A
	protected virtual void a(TPAction A_0)
	{
		base.CodeDone(A_0);
		if (A_0 != TPAction.paCalc)
		{
			this.f();
			return;
		}
		this.b();
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00011E34 File Offset: 0x00010E34
	protected virtual void a(byte[] A_0, int A_1, TPAction A_2)
	{
		if (A_2 != TPAction.paDecode)
		{
			base.CodeBuf(A_0, A_1, A_2);
		}
		if (new ArrayList(base.Actions).Contains(A_2))
		{
			int num = 0;
			int num2 = this.e();
			int i = A_1;
			if (A_2 == TPAction.paCalc)
			{
				this.a(A_0, 0, A_1);
			}
			else if (new ArrayList(new object[]
			{
				TPAction.paScramble,
				TPAction.paWipe
			}).Contains(A_2))
			{
				while (i > 0)
				{
					int num3 = i;
					if (num3 > num2)
					{
						num3 = num2;
					}
					this.a(A_0, num, num3);
					this.b();
					i -= num3;
					num += num3;
				}
			}
			else
			{
				while (i > 0)
				{
					int num3 = num2;
					if (num3 > i)
					{
						num3 = i;
					}
					this.a(this.c(), 0, num2);
					this.b();
					i -= num3;
					num += num3;
				}
			}
		}
		if (A_2 == TPAction.paDecode)
		{
			base.CodeBuf(A_0, A_1, A_2);
		}
	}
}
