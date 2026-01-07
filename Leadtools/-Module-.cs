using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Gdiplus;
using Leadtools;
using Leadtools.ImageProcessing;
using Leadtools.Internal;
using LM_Namespace;
using ltspellchecker;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00109F2C File Offset: 0x0010932C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00109F48 File Offset: 0x00109348
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00109F60 File Offset: 0x00109360
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00109F78 File Offset: 0x00109378
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00109F94 File Offset: 0x00109394
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsSafeForManagedCode()
	{
		if (((<Module>.__native_dllmain_reason != 4294967295U) ? 1 : 0) == 0)
		{
			return 1;
		}
		if (((<Module>.__native_vcclrit_reason != 4294967295U) ? 1 : 0) != 0)
		{
			return 1;
		}
		int num;
		if (((<Module>.__native_dllmain_reason == 1U) ? 1 : 0) == 0 && ((<Module>.__native_dllmain_reason == 0U) ? 1 : 0) == 0)
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00109FFC File Offset: 0x001093FC
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0010A01C File Offset: 0x0010941C
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		if (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.?A0xf0db7bd7.__xc_mp_a);
			if (ref <Module>.?A0xf0db7bd7.__xc_mp_a < ref <Module>.?A0xf0db7bd7.__xc_mp_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.?A0xf0db7bd7.__xc_mp_z))
					{
						goto IL_35;
					}
				}
				<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_35:
			<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0010A070 File Offset: 0x00109470
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasNative()
	{
		if (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.__xi_a);
			if (ref <Module>.__xi_a < ref <Module>.__xi_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.__xi_z))
					{
						goto IL_35;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_35:
			void** ptr2 = (void**)(&<Module>.__xc_a);
			if (ref <Module>.__xc_a < ref <Module>.__xc_z)
			{
				while (*(long*)ptr2 == 0L)
				{
					ptr2 += 8L / (long)sizeof(void*);
					if (ptr2 >= (void**)(&<Module>.__xc_z))
					{
						goto IL_62;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_62:
			<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0010A0F0 File Offset: 0x001094F0
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsInitialization()
	{
		int num;
		if ((<Module>.<CrtImplementationDetails>.DefaultDomain.HasPerProcess() != null && !<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA) || (<Module>.<CrtImplementationDetails>.DefaultDomain.HasNative() != null && !<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA && <Module>.__native_startup_state == (__enative_startup_state)0))
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0010A12C File Offset: 0x0010952C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0010A140 File Offset: 0x00109540
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x001138FC File Offset: 0x00112CFC
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00113910 File Offset: 0x00112D10
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00113924 File Offset: 0x00112D24
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00113938 File Offset: 0x00112D38
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0011394C File Offset: 0x00112D4C
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00113960 File Offset: 0x00112D60
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00113974 File Offset: 0x00112D74
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0010A32C File Offset: 0x0010972C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xi_vt_a), (method*)(&<Module>.?A0xf0db7bd7.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0010A360 File Offset: 0x00109760
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0010A380 File Offset: 0x00109780
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeNative(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during native initialization.\n");
		<Module>.__security_init_cookie();
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		if (<Module>.<CrtImplementationDetails>.NativeDll.IsSafeForManagedCode() == null)
		{
			<Module>._amsg_exit(33);
		}
		if (<Module>.__native_startup_state == (__enative_startup_state)1)
		{
			<Module>._amsg_exit(33);
		}
		else if (<Module>.__native_startup_state == (__enative_startup_state)0)
		{
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
			<Module>.__native_startup_state = (__enative_startup_state)1;
			if (<Module>._initterm_e((method*)(&<Module>.__xi_a), (method*)(&<Module>.__xi_z)) != 0)
			{
				<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0));
			}
			<Module>._initterm((method*)(&<Module>.__xc_a), (method*)(&<Module>.__xc_z));
			<Module>.__native_startup_state = (__enative_startup_state)2;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		}
	}

	// Token: 0x06000016 RID: 22 RVA: 0x0010A41C File Offset: 0x0010981C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during process initialization.\n");
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_m();
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xc_mp_a), (method*)(&<Module>.?A0xf0db7bd7.__xc_mp_z));
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0010A45C File Offset: 0x0010985C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xc_ma_a), (method*)(&<Module>.?A0xf0db7bd7.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0010A498 File Offset: 0x00109898
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0010A4C4 File Offset: 0x001098C4
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport._Initialize(LanguageSupport* A_0)
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = AppDomain.CurrentDomain.IsDefaultAppDomain();
		<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA = (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA || <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA);
		<Module>.<CrtImplementationDetails>.DoDllLanguageSupportValidation();
		void* ptr = <Module>._getFiberPtrId();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					void* ptr2 = Interlocked.CompareExchange(ref <Module>.__native_startup_lock, ptr, 0L);
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					<Module>.Sleep(1000);
				}
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeVtables(A_0);
			if (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeNative(A_0);
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerProcess(A_0);
			}
			else
			{
				num3 = ((<Module>.<CrtImplementationDetails>.DefaultDomain.NeedsInitialization() != 0) ? 1 : num3);
			}
		}
		finally
		{
			if (num == 0)
			{
				Interlocked.Exchange(ref <Module>.__native_startup_lock, 0L);
			}
		}
		if (num3 != 0)
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(A_0);
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(A_0);
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 1;
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(A_0);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0010A15C File Offset: 0x0010955C
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0010A170 File Offset: 0x00109570
	internal unsafe static int <CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(void* cookie)
	{
		<Module>._exit_callback();
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		if (<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			<Module>._cexit();
			<Module>.__native_startup_state = (__enative_startup_state)0;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		}
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		return 0;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0010A1AC File Offset: 0x001095AC
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain()
	{
		if (<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(null);
			}
			else
			{
				<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
			}
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0010A1E4 File Offset: 0x001095E4
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[PrePrepareMethod]
	internal static void <CrtImplementationDetails>.LanguageSupport.DomainUnload(object source, EventArgs arguments)
	{
		if (<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA != 0 && Interlocked.Exchange(ref <Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA, 1) == 0)
		{
			byte b = (Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0;
			<Module>._app_exit_callback();
			if (b != 0)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x0010A220 File Offset: 0x00109620
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Cleanup(LanguageSupport* A_0, Exception innerException)
	{
		try
		{
			bool flag = ((Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0) != 0;
			<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
		catch (Exception ex)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, ex);
		}
		catch (object obj)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, null);
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0010A5CC File Offset: 0x001099CC
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Initialize(LanguageSupport* A_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA);
				flag = true;
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport._Initialize(A_0);
		}
		catch (Exception ex)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, ex);
			}
			<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0), ex);
		}
		catch (object obj)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, null);
			}
			<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0), null);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0010A6BC File Offset: 0x00109ABC
	[DebuggerStepThrough]
	static unsafe <Module>()
	{
		LanguageSupport languageSupport;
		<Module>.<CrtImplementationDetails>.LanguageSupport.{ctor}(ref languageSupport);
		try
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.Initialize(ref languageSupport);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(<CrtImplementationDetails>.LanguageSupport.{dtor}), (void*)(&languageSupport));
			throw;
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.{dtor}(ref languageSupport);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0010A688 File Offset: 0x00109A88
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0010A6A4 File Offset: 0x00109AA4
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0010A294 File Offset: 0x00109694
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0010A2B8 File Offset: 0x001096B8
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0010A2E0 File Offset: 0x001096E0
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0010A308 File Offset: 0x00109708
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0010A780 File Offset: 0x00109B80
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void __ehvec_dtor(void* ptr, ulong size, int count, method pDtor)
	{
		int num = 0;
		ptr = (void*)((byte*)((long)count * (long)size) + ptr);
		try
		{
			for (;;)
			{
				count += -1;
				if (count < 0)
				{
					break;
				}
				ptr = (void*)((byte*)ptr - size);
				calli(System.Void(System.Void*), ptr, pDtor);
			}
			num = 1;
		}
		finally
		{
			if (num == 0)
			{
				<Module>.__ArrayUnwind(ptr, size, count, pDtor);
			}
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x0010A70C File Offset: 0x00109B0C
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static int ArrayUnwindFilter(_EXCEPTION_POINTERS* pExPtrs)
	{
		if (*(*(long*)pExPtrs) != -529697949)
		{
			return 0;
		}
		<Module>.terminate();
		return 0;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0010A72C File Offset: 0x00109B2C
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void __ArrayUnwind(void* ptr, ulong size, int count, method pDtor)
	{
		try
		{
			for (;;)
			{
				count += -1;
				if (count < 0)
				{
					break;
				}
				ptr = (void*)((byte*)ptr - size);
				calli(System.Void(System.Void*), ptr, pDtor);
			}
		}
		catch when (endfilter(<Module>.?A0xb5c87e7f.ArrayUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x0010A7DC File Offset: 0x00109BDC
	[DebuggerStepThrough]
	internal static ValueType <CrtImplementationDetails>.AtExitLock._handle()
	{
		if (<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA != null)
		{
			IntPtr value = new IntPtr(<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x0010ACB8 File Offset: 0x0010A0B8
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x0010A80C File Offset: 0x00109C0C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Set(object value)
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType == null)
		{
			valueType = GCHandle.Alloc(value);
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = GCHandle.ToIntPtr((GCHandle)valueType).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = value;
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0010A85C File Offset: 0x00109C5C
	[DebuggerStepThrough]
	internal static object <CrtImplementationDetails>.AtExitLock._lock_Get()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0010A880 File Offset: 0x00109C80
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Destruct()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0010A8A8 File Offset: 0x00109CA8
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0010ACD4 File Offset: 0x0010A0D4
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.AddRef()
	{
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() == null)
		{
			object value = new object();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
			<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA = 0;
		}
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA++;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0010A93C File Offset: 0x00109D3C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x0010A8C4 File Offset: 0x00109CC4
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000033 RID: 51 RVA: 0x0010A8DC File Offset: 0x00109CDC
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0010A8F4 File Offset: 0x00109CF4
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __global_lock()
	{
		bool result = false;
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() != null)
		{
			Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
			result = true;
		}
		return result;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0010A918 File Offset: 0x00109D18
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __global_unlock()
	{
		bool result = false;
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() != null)
		{
			Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
			result = true;
		}
		return result;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0010AD0C File Offset: 0x0010A10C
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0010A93C File Offset: 0x00109D3C
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0010A964 File Offset: 0x00109D64
	internal unsafe static int _atexit_helper(method func, ulong* __pexit_list_size, method** __ponexitend_e, method** __ponexitbegin_e)
	{
		method system.Void_u0020() = 0L;
		if (func == null)
		{
			return -1;
		}
		if (<Module>.?A0xc4a6f7f0.__global_lock() == 1)
		{
			try
			{
				method* ptr = <Module>._decode_pointer(*(long*)__ponexitbegin_e);
				method* ptr2 = <Module>._decode_pointer(*(long*)__ponexitend_e);
				method* ptr3 = ptr2 - ptr;
				if (*__pexit_list_size - 1UL < ptr3 >> 3)
				{
					try
					{
						ulong num = *__pexit_list_size * 8UL;
						ulong num2 = (num < 4096UL) ? num : 4096UL;
						IntPtr cb = new IntPtr((int)(num + num2));
						IntPtr pv = new IntPtr((void*)ptr);
						IntPtr intPtr = Marshal.ReAllocHGlobal(pv, cb);
						ptr2 = (method*)((byte*)intPtr.ToPointer() + ptr3);
						ptr = (method*)intPtr.ToPointer();
						ulong num3 = *__pexit_list_size;
						ulong num4 = (512UL < num3) ? 512UL : num3;
						*__pexit_list_size = num3 + num4;
					}
					catch (OutOfMemoryException)
					{
						IntPtr cb2 = new IntPtr((int)(*__pexit_list_size * 8UL + 12UL));
						IntPtr pv2 = new IntPtr((void*)ptr);
						IntPtr intPtr2 = Marshal.ReAllocHGlobal(pv2, cb2);
						ptr2 = (intPtr2.ToPointer() - ptr) / (IntPtr)sizeof(method) + ptr2;
						ptr = (method*)intPtr2.ToPointer();
						*__pexit_list_size += 4UL;
					}
				}
				*(long*)ptr2 = func;
				ptr2 += 8L / (long)sizeof(method);
				system.Void_u0020() = func;
				*(long*)__ponexitbegin_e = <Module>._encode_pointer((void*)ptr);
				*(long*)__ponexitend_e = <Module>._encode_pointer((void*)ptr2);
			}
			catch (OutOfMemoryException)
			{
			}
			finally
			{
				<Module>.?A0xc4a6f7f0.__global_unlock();
			}
			if (system.Void_u0020() != null)
			{
				return 0;
			}
		}
		return -1;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0010AADC File Offset: 0x00109EDC
	internal unsafe static void _exit_callback()
	{
		if (<Module>.?A0xc4a6f7f0.__exit_list_size != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitbegin_m);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitend_m);
			if (ptr != -1L && ptr != null && ptr2 != null)
			{
				method* ptr3 = ptr;
				method* ptr4 = ptr2;
				for (;;)
				{
					ptr2 -= 8L / (long)sizeof(method);
					if (ptr2 < ptr)
					{
						break;
					}
					if (*(long*)ptr2 != <Module>._encoded_null())
					{
						void* ptr5 = <Module>._decode_pointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), ptr5);
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitbegin_m);
						method* ptr7 = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitend_m);
						if (ptr3 != ptr6 || ptr4 != ptr7)
						{
							ptr3 = ptr6;
							ptr = ptr6;
							ptr4 = ptr7;
							ptr2 = ptr7;
						}
					}
				}
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
			}
			<Module>.?A0xc4a6f7f0.__dealloc_global_lock();
		}
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0010AD24 File Offset: 0x0010A124
	[DebuggerStepThrough]
	internal static int _initatexit_m()
	{
		int result = 0;
		if (<Module>.?A0xc4a6f7f0.__alloc_global_lock() == 1)
		{
			<Module>.?A0xc4a6f7f0.__onexitbegin_m = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.?A0xc4a6f7f0.__onexitend_m = <Module>.?A0xc4a6f7f0.__onexitbegin_m;
			<Module>.?A0xc4a6f7f0.__exit_list_size = 32UL;
			result = 1;
		}
		return result;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x0010AD6C File Offset: 0x0010A16C
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x0010AB88 File Offset: 0x00109F88
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0xc4a6f7f0.__exit_list_size, &<Module>.?A0xc4a6f7f0.__onexitend_m, &<Module>.?A0xc4a6f7f0.__onexitbegin_m);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0010AD88 File Offset: 0x0010A188
	[DebuggerStepThrough]
	internal static int _initatexit_app_domain()
	{
		if (<Module>.?A0xc4a6f7f0.__alloc_global_lock() == 1)
		{
			<Module>.__onexitbegin_app_domain = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.__onexitend_app_domain = <Module>.__onexitbegin_app_domain;
			<Module>.__exit_list_size_app_domain = 32UL;
		}
		return 1;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0010ABB0 File Offset: 0x00109FB0
	internal unsafe static void _app_exit_callback()
	{
		if (<Module>.__exit_list_size_app_domain != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.__onexitbegin_app_domain);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.__onexitend_app_domain);
			try
			{
				if (ptr != -1L && ptr != null && ptr2 != null)
				{
					method* ptr3 = ptr;
					method* ptr4 = ptr2;
					for (;;)
					{
						do
						{
							ptr2 -= 8L / (long)sizeof(method);
						}
						while (ptr2 >= ptr && *(long*)ptr2 == <Module>._encoded_null());
						if (ptr2 < ptr)
						{
							break;
						}
						method system.Void_u0020() = <Module>._decode_pointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), system.Void_u0020());
						method* ptr5 = <Module>._decode_pointer((void*)<Module>.__onexitbegin_app_domain);
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.__onexitend_app_domain);
						if (ptr3 != ptr5 || ptr4 != ptr6)
						{
							ptr3 = ptr5;
							ptr = ptr5;
							ptr4 = ptr6;
							ptr2 = ptr6;
						}
					}
				}
			}
			finally
			{
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
				<Module>.?A0xc4a6f7f0.__dealloc_global_lock();
			}
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x0010ADCC File Offset: 0x0010A1CC
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x0010AC90 File Offset: 0x0010A090
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x0010B1C4 File Offset: 0x0010A5C4
	internal unsafe static void {dtor}(bad_alloc* A_0)
	{
		*A_0 = ref <Module>.??_7bad_alloc@std@@6B@;
		<Module>.std.exception.{dtor}(A_0);
	}

	// Token: 0x06000042 RID: 66 RVA: 0x0010B170 File Offset: 0x0010A570
	internal unsafe static void* __vecDelDtor(bad_alloc* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			bad_alloc* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 24UL, *ptr, ldftn(std.bad_alloc.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete(ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7bad_alloc@std@@6B@;
		<Module>.std.exception.{dtor}(A_0);
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0010B118 File Offset: 0x0010A518
	internal unsafe static _Container_base_aux* {ctor}(_Container_base_aux* A_0, _Container_base_aux* A_1)
	{
		return A_0;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x0010ADE8 File Offset: 0x0010A1E8
	internal unsafe static void {dtor}(logic_error* A_0)
	{
		*A_0 = ref <Module>.??_7logic_error@std@@6B@;
		try
		{
			<Module>.std.basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>.{dtor}(A_0 + 24L);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.exception.{dtor}), A_0);
			throw;
		}
		<Module>.std.exception.{dtor}(A_0);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x0010AE38 File Offset: 0x0010A238
	internal unsafe static sbyte* what(logic_error* A_0)
	{
		return <Module>.std.basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>.c_str(A_0 + 24L);
	}

	// Token: 0x06000046 RID: 70 RVA: 0x0010AE50 File Offset: 0x0010A250
	internal unsafe static void* __vecDelDtor(logic_error* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			logic_error* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 64UL, *ptr, ldftn(std.logic_error.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		<Module>.std.logic_error.{dtor}(A_0);
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x0010B280 File Offset: 0x0010A680
	internal unsafe static void {dtor}(out_of_range* A_0)
	{
		*A_0 = ref <Module>.??_7out_of_range@std@@6B@;
		<Module>.std.logic_error.{dtor}(A_0);
	}

	// Token: 0x06000048 RID: 72 RVA: 0x0010B22C File Offset: 0x0010A62C
	internal unsafe static void* __vecDelDtor(out_of_range* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			out_of_range* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 64UL, *ptr, ldftn(std.out_of_range.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7out_of_range@std@@6B@;
		<Module>.std.logic_error.{dtor}(A_0);
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0010AE98 File Offset: 0x0010A298
	internal unsafe static void {dtor}(runtime_error* A_0)
	{
		*A_0 = ref <Module>.??_7runtime_error@std@@6B@;
		try
		{
			<Module>.std.basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>.{dtor}(A_0 + 24L);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.exception.{dtor}), A_0);
			throw;
		}
		<Module>.std.exception.{dtor}(A_0);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0010AE38 File Offset: 0x0010A238
	internal unsafe static sbyte* what(runtime_error* A_0)
	{
		return <Module>.std.basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>.c_str(A_0 + 24L);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x0010AEE8 File Offset: 0x0010A2E8
	internal unsafe static void* __vecDelDtor(runtime_error* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			runtime_error* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 64UL, *ptr, ldftn(std.runtime_error.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		<Module>.std.runtime_error.{dtor}(A_0);
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x0600004C RID: 76 RVA: 0x0010AF30 File Offset: 0x0010A330
	internal unsafe static runtime_error* {ctor}(runtime_error* A_0, runtime_error* A_1)
	{
		<Module>.std.exception.{ctor}(A_0, A_1);
		try
		{
			*A_0 = ref <Module>.??_7runtime_error@std@@6B@;
			<Module>.std.basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>.{ctor}(A_0 + 24L, A_1 + 24L);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.exception.{dtor}), A_0);
			throw;
		}
		return A_0;
	}

	// Token: 0x0600004D RID: 77 RVA: 0x0010B1E4 File Offset: 0x0010A5E4
	internal unsafe static out_of_range* {ctor}(out_of_range* A_0, out_of_range* A_1)
	{
		<Module>.std.logic_error.{ctor}(A_0, A_1);
		try
		{
			*A_0 = ref <Module>.??_7out_of_range@std@@6B@;
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.logic_error.{dtor}), A_0);
			throw;
		}
		return A_0;
	}

	// Token: 0x0600004E RID: 78 RVA: 0x0010AF88 File Offset: 0x0010A388
	internal unsafe static logic_error* {ctor}(logic_error* A_0, logic_error* A_1)
	{
		<Module>.std.exception.{ctor}(A_0, A_1);
		try
		{
			*A_0 = ref <Module>.??_7logic_error@std@@6B@;
			<Module>.std.basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>.{ctor}(A_0 + 24L, A_1 + 24L);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.exception.{dtor}), A_0);
			throw;
		}
		return A_0;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x0010B07C File Offset: 0x0010A47C
	internal unsafe static void {dtor}(ios_base.failure* A_0)
	{
		*A_0 = ref <Module>.??_7failure@ios_base@std@@6B@;
		<Module>.std.runtime_error.{dtor}(A_0);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x0010B028 File Offset: 0x0010A428
	internal unsafe static void* __vecDelDtor(ios_base.failure* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			ios_base.failure* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 64UL, *ptr, ldftn(std.ios_base.failure.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7failure@ios_base@std@@6B@;
		<Module>.std.runtime_error.{dtor}(A_0);
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0010AFE0 File Offset: 0x0010A3E0
	internal unsafe static ios_base.failure* {ctor}(ios_base.failure* A_0, ios_base.failure* A_1)
	{
		<Module>.std.runtime_error.{ctor}(A_0, A_1);
		try
		{
			*A_0 = ref <Module>.??_7failure@ios_base@std@@6B@;
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.runtime_error.{dtor}), A_0);
			throw;
		}
		return A_0;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0010B09C File Offset: 0x0010A49C
	internal static void _AtModuleExit_m(method pf)
	{
		if (<Module>._atexit_m_appdomain(pf) != 0)
		{
			<Module>.abort();
		}
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0010B0B8 File Offset: 0x0010A4B8
	internal unsafe static _Fac_node* {ctor}(_Fac_node* A_0, _Fac_node* _Nextarg, locale.facet* _Facptrarg)
	{
		*A_0 = _Nextarg;
		*(A_0 + 8L) = _Facptrarg;
		return A_0;
	}

	// Token: 0x06000054 RID: 84 RVA: 0x0010B0D0 File Offset: 0x0010A4D0
	internal unsafe static void {dtor}(_Fac_node* A_0)
	{
		locale.facet* ptr = <Module>.std.locale.facet._Decref(*(A_0 + 8L));
		if (ptr != null)
		{
			object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32), ptr, 1, *(*(long*)ptr));
		}
	}

	// Token: 0x06000055 RID: 85 RVA: 0x0010B2A0 File Offset: 0x0010A6A0
	internal unsafe static void _Fac_tidy_m()
	{
		bool flag = false;
		int num = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				<Module>.std._Lockit._Lockit_ctor(num);
				flag = true;
			}
			while (<Module>.std.?A0x3268ab9e._Fac_head != null)
			{
				_Fac_node* ptr = <Module>.std.?A0x3268ab9e._Fac_head;
				<Module>.std.?A0x3268ab9e._Fac_head = *(long*)<Module>.std.?A0x3268ab9e._Fac_head;
				void* ptr2 = <Module>.std._Fac_node.__delDtor(ptr, 1U);
			}
		}
		finally
		{
			if (flag)
			{
				<Module>.std._Lockit._Lockit_dtor(num);
			}
		}
	}

	// Token: 0x06000056 RID: 86 RVA: 0x0010B0F8 File Offset: 0x0010A4F8
	internal unsafe static void* __delDtor(_Fac_node* A_0, uint A_1)
	{
		<Module>.std._Fac_node.{dtor}(A_0);
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000057 RID: 87 RVA: 0x0010B330 File Offset: 0x0010A730
	internal unsafe static void facet_Register_m(locale.facet* A_0)
	{
		if (<Module>.std.?A0x3268ab9e._Fac_head == null)
		{
			<Module>._AtModuleExit_m(ldftn(_Fac_tidy_m));
		}
		_Fac_node* ptr = <Module>.@new(16UL);
		_Fac_node* ptr2;
		try
		{
			if (ptr != null)
			{
				*(long*)ptr = <Module>.std.?A0x3268ab9e._Fac_head;
				*(long*)(ptr + 8L / (long)sizeof(_Fac_node)) = A_0;
				ptr2 = ptr;
			}
			else
			{
				ptr2 = 0L;
			}
		}
		catch
		{
			<Module>.delete((void*)ptr);
			throw;
		}
		<Module>.std.?A0x3268ab9e._Fac_head = ptr2;
	}

	// Token: 0x06000058 RID: 88 RVA: 0x0010B118 File Offset: 0x0010A518
	internal unsafe static allocator<char>* {ctor}(allocator<char>* A_0, allocator<char>* A_1)
	{
		return A_0;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x0010B128 File Offset: 0x0010A528
	internal unsafe static bad_alloc* {ctor}(bad_alloc* A_0, bad_alloc* A_1)
	{
		<Module>.std.exception.{ctor}(A_0, A_1);
		try
		{
			*A_0 = ref <Module>.??_7bad_alloc@std@@6B@;
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(std.exception.{dtor}), A_0);
			throw;
		}
		return A_0;
	}

	// Token: 0x0600005A RID: 90 RVA: 0x0010B3AC File Offset: 0x0010A7AC
	[DebuggerStepThrough]
	internal unsafe static int _initterm_e(method* pfbegin, method* pfend)
	{
		int num = 0;
		if (pfbegin < pfend)
		{
			while (num == 0)
			{
				ulong num2 = (ulong)(*(long*)pfbegin);
				if (num2 != 0UL)
				{
					num = calli(System.Int32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num2);
				}
				pfbegin += 8L / (long)sizeof(method);
				if (pfbegin >= pfend)
				{
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0010B3DC File Offset: 0x0010A7DC
	[DebuggerStepThrough]
	internal unsafe static void _initterm(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				ulong num = (ulong)(*(long*)pfbegin);
				if (num != 0UL)
				{
					calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num);
				}
				pfbegin += 8L / (long)sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x0600005C RID: 92 RVA: 0x0010B404 File Offset: 0x0010A804
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x0600005D RID: 93 RVA: 0x0010B454 File Offset: 0x0010A854
	[DebuggerStepThrough]
	internal unsafe static void _initterm_m(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				ulong num = (ulong)(*(long*)pfbegin);
				if (num != 0UL)
				{
					object obj = calli(System.Void modopt(System.Runtime.CompilerServices.IsConst)*(), <Module>.<CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(num));
				}
				pfbegin += 8L / (long)sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x0600005E RID: 94 RVA: 0x0010B428 File Offset: 0x0010A828
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x0600005F RID: 95 RVA: 0x0010B484 File Offset: 0x0010A884
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x0010B484 File Offset: 0x0010A884
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindDelDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0010B4C8 File Offset: 0x0010A8C8
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindVecDtor(method pVecDtor, void* ptr, ulong size, int count, method pDtor)
	{
		try
		{
			calli(System.Void(System.Void*,System.UInt64,System.Int32,System.Void (System.Void*)), ptr, size, count, pDtor, pVecDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00113530 File Offset: 0x00112930
	internal static void ??__E?A0x61b3a15e@LT_NaN@@YMXXZ()
	{
		<Module>.?A0x61b3a15e.LT_NaN = <Module>.?A0x61b3a15e._mynan;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000DA44 File Offset: 0x0000CE44
	internal unsafe static void DeleteArray<struct\u0020tagRGBQUAD>(int line, char* fileName, tagRGBQUAD* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020short,unsigned\u0020short>(ushort* dest, ushort* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00003890 File Offset: 0x00002C90
	internal unsafe static int MyAllocateBitmapCallback(_ALLOCATEBITMAPCALLBACKDATA* pData, void* __unnamed001)
	{
		return RasterDefaults.DoRasterImageAllocateCallback(pData);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_MEMORYSTATUS>(_MEMORYSTATUS* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00003BB4 File Offset: 0x00002FB4
	internal static ref char PtrToStringChars(string s)
	{
		ref byte ptr = s;
		if (ref ptr != null)
		{
			ptr = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr;
		}
		return ref ptr;
	}

	// Token: 0x06000069 RID: 105 RVA: 0x0000D984 File Offset: 0x0000CD84
	internal unsafe static M2UM<Leadtools::RasterRegionXForm,_RGNXFORM>* {ctor}(M2UM<Leadtools::RasterRegionXForm,_RGNXFORM>* A_0, RasterRegionXForm managed)
	{
		if (managed != null)
		{
			IntPtr value = new IntPtr(A_0);
			managed.ToUnmanaged(value);
		}
		return A_0;
	}

	// Token: 0x0600006A RID: 106 RVA: 0x0000D9E4 File Offset: 0x0000CDE4
	internal unsafe static _RGNXFORM* Get(M2UM<Leadtools::RasterRegionXForm,_RGNXFORM>* A_0, RasterRegionXForm managed)
	{
		return (managed != null) ? A_0 : 0L;
	}

	// Token: 0x0600006B RID: 107 RVA: 0x0000D9A4 File Offset: 0x0000CDA4
	internal unsafe static void Exit(M2UM<Leadtools::RasterRegionXForm,_RGNXFORM>* A_0, RasterRegionXForm managed)
	{
		if (managed != null)
		{
			IntPtr value = new IntPtr(A_0);
			managed.FromUnmanaged(value);
		}
	}

	// Token: 0x0600006C RID: 108 RVA: 0x0000D9C4 File Offset: 0x0000CDC4
	internal unsafe static M2UM<Leadtools::RasterCurve,_CURVE>* {ctor}(M2UM<Leadtools::RasterCurve,_CURVE>* A_0, RasterCurve managed)
	{
		if (managed != null)
		{
			IntPtr value = new IntPtr(A_0);
			managed.ToUnmanaged(value);
		}
		return A_0;
	}

	// Token: 0x0600006D RID: 109 RVA: 0x0000D9E4 File Offset: 0x0000CDE4
	internal unsafe static _CURVE* Get(M2UM<Leadtools::RasterCurve,_CURVE>* A_0, RasterCurve managed)
	{
		return (managed != null) ? A_0 : 0L;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x0000D9FC File Offset: 0x0000CDFC
	internal unsafe static M2UM<Leadtools::RasterHsvColor,_HSVREF>* {ctor}(M2UM<Leadtools::RasterHsvColor,_HSVREF>* A_0, ValueType managed)
	{
		if (managed != null)
		{
			IntPtr value = new IntPtr(A_0);
			((RasterHsvColor)managed).ToUnmanaged(value);
		}
		return A_0;
	}

	// Token: 0x0600006F RID: 111 RVA: 0x0000D9E4 File Offset: 0x0000CDE4
	internal unsafe static _HSVREF* Get(M2UM<Leadtools::RasterHsvColor,_HSVREF>* A_0, ValueType managed)
	{
		return (managed != null) ? A_0 : 0L;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD\u0020[256]>($ArrayType$$$BY0BAA@UtagRGBQUAD@@* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020tagRGBQUAD,struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, tagRGBQUAD* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x0007657C File Offset: 0x0007597C
	internal unsafe static _BITMAPHANDLE* NewSingle<struct\u0020_BITMAPHANDLE>(int line, char* fileName, _BITMAPHANDLE* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x0000DA24 File Offset: 0x0000CE24
	internal unsafe static void DeleteSingle<struct\u0020_BITMAPHANDLE>(int line, char* fileName, _BITMAPHANDLE* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0001FBFC File Offset: 0x0001EFFC
	internal unsafe static tagRGBQUAD* NewArray<struct\u0020tagRGBQUAD>(int line, char* fileName, tagRGBQUAD* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020tagL_RGBQUAD16,struct\u0020tagL_RGBQUAD16>(tagL_RGBQUAD16* dest, tagL_RGBQUAD16* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020short>(byte* dest, ushort* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x0000DA44 File Offset: 0x0000CE44
	internal unsafe static void DeleteArray<struct\u0020tagPOINT>(int line, char* fileName, tagPOINT* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0000DA44 File Offset: 0x0000CE44
	internal unsafe static void DeleteArray<struct\u0020tagL_RGBQUAD16>(int line, char* fileName, tagL_RGBQUAD16* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_OVERLAYATTRIBUTES>(_OVERLAYATTRIBUTES* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0001FBFC File Offset: 0x0001EFFC
	internal unsafe static tagL_RGBQUAD16* NewArray<struct\u0020tagL_RGBQUAD16>(int line, char* fileName, tagL_RGBQUAD16* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x0001FBFC File Offset: 0x0001EFFC
	internal unsafe static tagPOINT* NewArray<struct\u0020tagPOINT>(int line, char* fileName, tagPOINT* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00018210 File Offset: 0x00017610
	internal unsafe static RasterImageResizeThunk* {ctor}(RasterImageResizeThunk* A_0, RasterImageResize receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00013E84 File Offset: 0x00013284
	internal unsafe static void {dtor}(Callback2DelegateThunk<Leadtools::RasterImageResize>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00013F18 File Offset: 0x00013318
	internal unsafe static int SizeCallback(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.DoResize(pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00018210 File Offset: 0x00017610
	internal unsafe static Callback2DelegateThunk<Leadtools::RasterImageResize>* {ctor}(Callback2DelegateThunk<Leadtools::RasterImageResize>* A_0, RasterImageResize receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x06000081 RID: 129 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static RasterImageResize Receiver(Callback2DelegateThunk<Leadtools::RasterImageResize>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000082 RID: 130 RVA: 0x0001F8A8 File Offset: 0x0001ECA8
	internal unsafe static Callback2DelegateThunk<Leadtools::RasterImageResize>* Thunk(void* userData)
	{
		return userData;
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00014344 File Offset: 0x00013744
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<Leadtools::RasterImageResize\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000084 RID: 132 RVA: 0x0001847C File Offset: 0x0001787C
	internal unsafe static gcroot<Leadtools::RasterImageResize\u0020^>* {ctor}(gcroot<Leadtools::RasterImageResize\u0020^>* A_0, RasterImageResize t)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(t)).ToPointer();
		return A_0;
	}

	// Token: 0x06000085 RID: 133 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static RasterImageResize PE$AAVRasterImageResize@Leadtools@@(gcroot<Leadtools::RasterImageResize\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x0007657C File Offset: 0x0007597C
	internal unsafe static RasterImageResizeThunk* NewSingle<class\u0020Leadtools::RasterImageResizeThunk>(int line, char* fileName, RasterImageResizeThunk* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x06000087 RID: 135 RVA: 0x0001436C File Offset: 0x0001376C
	internal unsafe static void DeleteSingle<class\u0020Leadtools::RasterImageResizeThunk>(int line, char* fileName, RasterImageResizeThunk* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		if (p != null)
		{
			IntPtr value = new IntPtr(*(long*)p);
			((GCHandle)value).Free();
			*(long*)p = 0L;
			<Module>.delete((void*)p);
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000143B0 File Offset: 0x000137B0
	internal unsafe static void* __delDtor(RasterImageResizeThunk* A_0, uint A_1)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00013E84 File Offset: 0x00013284
	internal unsafe static void {dtor}(RasterImageResizeThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<wchar_t>(char* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00017240 File Offset: 0x00016640
	internal unsafe static MyString* {ctor}(MyString* A_0, string str)
	{
		*A_0 = ref <Module>.??_7MyString@Leadtools@@6B@;
		if (str != null)
		{
			IntPtr intPtr = Marshal.StringToHGlobalUni(str);
			*(A_0 + 8L) = intPtr.ToPointer();
		}
		else
		{
			*(A_0 + 8L) = 0L;
		}
		return A_0;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0001727C File Offset: 0x0001667C
	internal unsafe static void {dtor}(MyString* A_0)
	{
		*A_0 = ref <Module>.??_7MyString@Leadtools@@6B@;
		ulong num = (ulong)(*(A_0 + 8L));
		if (num != 0UL)
		{
			IntPtr hglobal = new IntPtr(num);
			Marshal.FreeHGlobal(hglobal);
		}
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000172A8 File Offset: 0x000166A8
	internal unsafe static void* __vecDelDtor(MyString* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			MyString* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 16UL, *ptr, ldftn(Leadtools.MyString.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7MyString@Leadtools@@6B@;
		ulong num = (ulong)(*(A_0 + 8L));
		if (num != 0UL)
		{
			IntPtr hglobal = new IntPtr(num);
			Marshal.FreeHGlobal(hglobal);
		}
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00018210 File Offset: 0x00017610
	internal unsafe static RasterCommandThunk* {ctor}(RasterCommandThunk* A_0, RasterCommand receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00018238 File Offset: 0x00017638
	internal unsafe static int StatusCallback(int percentComplete, void* userData)
	{
		IntPtr value = new IntPtr(*(long*)userData);
		return ((GCHandle)value).Target.DoProgress(percentComplete);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00013E84 File Offset: 0x00013284
	internal unsafe static void {dtor}(Callback2DelegateThunk<Leadtools::ImageProcessing::RasterCommand>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00013E84 File Offset: 0x00013284
	internal unsafe static void {dtor}(RasterCommandThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00018210 File Offset: 0x00017610
	internal unsafe static Callback2DelegateThunk<Leadtools::ImageProcessing::RasterCommand>* {ctor}(Callback2DelegateThunk<Leadtools::ImageProcessing::RasterCommand>* A_0, RasterCommand receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static RasterCommand Receiver(Callback2DelegateThunk<Leadtools::ImageProcessing::RasterCommand>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0001F8A8 File Offset: 0x0001ECA8
	internal unsafe static Callback2DelegateThunk<Leadtools::ImageProcessing::RasterCommand>* Thunk(void* userData)
	{
		return userData;
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00014344 File Offset: 0x00013744
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<Leadtools::ImageProcessing::RasterCommand\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0001847C File Offset: 0x0001787C
	internal unsafe static gcroot<Leadtools::ImageProcessing::RasterCommand\u0020^>* {ctor}(gcroot<Leadtools::ImageProcessing::RasterCommand\u0020^>* A_0, RasterCommand t)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(t)).ToPointer();
		return A_0;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static RasterCommand PE$AAVRasterCommand@ImageProcessing@Leadtools@@(gcroot<Leadtools::ImageProcessing::RasterCommand\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00018210 File Offset: 0x00017610
	internal unsafe static ColorResolutionCommandThunk* {ctor}(ColorResolutionCommandThunk* A_0, ColorResolutionCommand receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00018DC8 File Offset: 0x000181C8
	internal unsafe static int ColorResCallback(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nLines, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.DoCallback(pBitmap, pBuffer, nLines);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00013E84 File Offset: 0x00013284
	internal unsafe static void {dtor}(Callback2DelegateThunk<Leadtools::ImageProcessing::ColorResolutionCommand>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00013E84 File Offset: 0x00013284
	internal unsafe static void {dtor}(ColorResolutionCommandThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00018210 File Offset: 0x00017610
	internal unsafe static Callback2DelegateThunk<Leadtools::ImageProcessing::ColorResolutionCommand>* {ctor}(Callback2DelegateThunk<Leadtools::ImageProcessing::ColorResolutionCommand>* A_0, ColorResolutionCommand receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x0600009D RID: 157 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static ColorResolutionCommand Receiver(Callback2DelegateThunk<Leadtools::ImageProcessing::ColorResolutionCommand>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x0600009E RID: 158 RVA: 0x0001F8A8 File Offset: 0x0001ECA8
	internal unsafe static Callback2DelegateThunk<Leadtools::ImageProcessing::ColorResolutionCommand>* Thunk(void* userData)
	{
		return userData;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00014344 File Offset: 0x00013744
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<Leadtools::ImageProcessing::ColorResolutionCommand\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x0001847C File Offset: 0x0001787C
	internal unsafe static gcroot<Leadtools::ImageProcessing::ColorResolutionCommand\u0020^>* {ctor}(gcroot<Leadtools::ImageProcessing::ColorResolutionCommand\u0020^>* A_0, ColorResolutionCommand t)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(t)).ToPointer();
		return A_0;
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static ColorResolutionCommand PE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@(gcroot<Leadtools::ImageProcessing::ColorResolutionCommand\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x0001FBFC File Offset: 0x0001EFFC
	internal unsafe static tagRECT* NewArray<struct\u0020tagRECT>(int line, char* fileName, tagRECT* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x0001EEBC File Offset: 0x0001E2BC
	internal unsafe static ltspellchecker.ISpellChecker* {ctor}(ltspellchecker.ISpellChecker* A_0)
	{
		*A_0 = ref <Module>.??_7ISpellChecker@ltspellchecker@@6B@;
		return A_0;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0001EEA4 File Offset: 0x0001E2A4
	internal unsafe static void {dtor}(ltspellchecker.ISpellChecker* A_0)
	{
		*A_0 = ref <Module>.??_7ISpellChecker@ltspellchecker@@6B@;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0001EEBC File Offset: 0x0001E2BC
	internal unsafe static ltspellchecker.ISpellChecker* {ctor}(ltspellchecker.ISpellChecker* A_0, ltspellchecker.ISpellChecker* A_1)
	{
		*A_0 = ref <Module>.??_7ISpellChecker@ltspellchecker@@6B@;
		return A_0;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x0001F8A8 File Offset: 0x0001ECA8
	internal unsafe static ltspellchecker.ISpellChecker* =(ltspellchecker.ISpellChecker* A_0, ltspellchecker.ISpellChecker* A_1)
	{
		return A_0;
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0001EED4 File Offset: 0x0001E2D4
	internal unsafe static void* __delDtor(ltspellchecker.ISpellChecker* A_0, uint A_1)
	{
		*A_0 = ref <Module>.??_7ISpellChecker@ltspellchecker@@6B@;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x0001EEF8 File Offset: 0x0001E2F8
	internal unsafe static void* __vecDelDtor(ltspellchecker.ISpellChecker* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			ltspellchecker.ISpellChecker* ptr = A_0 - 4L;
			<Module>.__ehvec_dtor(A_0, 8UL, *ptr, ldftn(ltspellchecker.ISpellChecker.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7ISpellChecker@ltspellchecker@@6B@;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0001F324 File Offset: 0x0001E724
	internal unsafe static L_HFILE__* Open(char* pFile, int nMode, int nShare, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.Open(pFile, nMode, nShare, pUserData);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x0001F354 File Offset: 0x0001E754
	internal unsafe static uint Read(L_HFILE__* nFd, byte* pBuf, uint uCount, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.Read(nFd, pBuf, uCount, pUserData);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x0001F384 File Offset: 0x0001E784
	internal unsafe static uint Write(L_HFILE__* nFd, byte* pBuf, uint uCount, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.Write(nFd, pBuf, uCount, pUserData);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x0001F3B4 File Offset: 0x0001E7B4
	internal unsafe static long Seek(L_HFILE__* nFd, long nPos, int nOrigin, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.Seek(nFd, nPos, nOrigin, pUserData);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x0001F3E4 File Offset: 0x0001E7E4
	internal unsafe static int Close(L_HFILE__* nFd, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.Close(nFd, pUserData);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static RasterStreamRedirects Receiver(Callback2DelegateThunk<Leadtools::Internal::RasterStreamRedirects>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x0001F8A8 File Offset: 0x0001ECA8
	internal unsafe static Callback2DelegateThunk<Leadtools::Internal::RasterStreamRedirects>* Thunk(void* userData)
	{
		return userData;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x0001F8B8 File Offset: 0x0001ECB8
	internal unsafe static RasterStreamRedirects PE$AAVRasterStreamRedirects@Internal@Leadtools@@(gcroot<Leadtools::Internal::RasterStreamRedirects\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x0001FBFC File Offset: 0x0001EFFC
	internal unsafe static void** NewArray<void\u0020*>(int line, char* fileName, void** p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x0000DA44 File Offset: 0x0000CE44
	internal unsafe static void DeleteArray<void\u0020*>(int line, char* fileName, void** p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x0001FC18 File Offset: 0x0001F018
	internal unsafe static long DispatchMessage(tagMSG* lpMsg)
	{
		return <Module>.DispatchMessageW(lpMsg);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020L_MATRIX,struct\u0020L_MATRIX>(L_MATRIX* dest, L_MATRIX* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00113548 File Offset: 0x00112948
	internal unsafe static void ??__E?A0x285ecfa5@_emptyPoint@@YMXXZ()
	{
		<Module>.?A0x285ecfa5._emptyPoint = <Module>.?A0x285ecfa5.LT_NaN;
		*(ref <Module>.?A0x285ecfa5._emptyPoint + 8) = <Module>.?A0x285ecfa5.LT_NaN;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00113570 File Offset: 0x00112970
	internal static void ??__E?A0x61b3a15e@LT_NaN@@YMXXZ()
	{
		<Module>.?A0x285ecfa5.LT_NaN = <Module>.?A0x285ecfa5._mynan;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x0002A63C File Offset: 0x00029A3C
	internal static int abs(int _X)
	{
		return Math.Abs(_X);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020tagBITMAPINFOHEADER,struct\u0020_BITMAPINFO3>(tagBITMAPINFOHEADER* dest, _BITMAPINFO3* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x0002CB7C File Offset: 0x0002BF7C
	internal unsafe static int GetObject(void* h, int c, void* pv)
	{
		return <Module>.GetObjectW(h, c, pv);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00113588 File Offset: 0x00112988
	internal unsafe static void ??__E?A0x93abbe15@_gdiPlusCriticalSection@@YMXXZ()
	{
		if (*(ref <Module>.?A0x93abbe15._gdiPlusCriticalSection + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x93abbe15._gdiPlusCriticalSection + 8);
			*(ref <Module>.?A0x93abbe15._gdiPlusCriticalSection + 48) = 1;
		}
		<Module>._atexit_m(ldftn(?A0x93abbe15.??__F?A0x93abbe15@_gdiPlusCriticalSection@@YMXXZ));
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00113990 File Offset: 0x00112D90
	internal unsafe static void ??__F?A0x93abbe15@_gdiPlusCriticalSection@@YMXXZ()
	{
		<Module>.?A0x93abbe15._gdiPlusCriticalSection = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(ref <Module>.?A0x93abbe15._gdiPlusCriticalSection + 8);
		*(ref <Module>.?A0x93abbe15._gdiPlusCriticalSection + 48) = 0;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x001135C4 File Offset: 0x001129C4
	internal static void ??__E?A0x93abbe15@_gdiPlusInput@@YMXXZ()
	{
		<Module>.Gdiplus.GdiplusStartupInput.{ctor}(ref <Module>.?A0x93abbe15._gdiPlusInput, 0L, 0, 0);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x0002E4FC File Offset: 0x0002D8FC
	internal unsafe static void DeleteSingle<class\u0020Gdiplus::Bitmap>(int line, char* fileName, Bitmap* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32), p, 1, *(*(long*)p));
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_PAINTCALLBACKDATA>(_PAINTCALLBACKDATA* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x0002E538 File Offset: 0x0002D938
	internal unsafe static void DeleteSingle<class\u0020Gdiplus::Graphics>(int line, char* fileName, Graphics* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.Gdiplus.Graphics.__delDtor(p, 1U);
		}
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x0002E55C File Offset: 0x0002D95C
	internal unsafe static void DeleteSingle<class\u0020Gdiplus::ImageAttributes>(int line, char* fileName, ImageAttributes* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.Gdiplus.ImageAttributes.__delDtor(p, 1U);
		}
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x0007657C File Offset: 0x0007597C
	internal unsafe static GdiPlusPaintCallbacks* NewSingle<class\u0020GdiPlusPaintCallbacks>(int line, char* fileName, GdiPlusPaintCallbacks* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0000DA24 File Offset: 0x0000CE24
	internal unsafe static void DeleteSingle<class\u0020GdiPlusPaintCallbacks>(int line, char* fileName, GdiPlusPaintCallbacks* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x0002E5F4 File Offset: 0x0002D9F4
	internal unsafe static void Leave(LTCriticalSection* A_0)
	{
		<Module>.LeaveCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0002E60C File Offset: 0x0002DA0C
	internal unsafe static void Enter(LTCriticalSection* A_0)
	{
		if (*(A_0 + 48L) == 0)
		{
			<Module>.InitializeCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
			*(A_0 + 48L) = 1;
		}
		<Module>.EnterCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x0002E63C File Offset: 0x0002DA3C
	internal unsafe static void {dtor}(LTCriticalSection* A_0)
	{
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
		*(A_0 + 48L) = 0;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0002E660 File Offset: 0x0002DA60
	internal unsafe static void* __vecDelDtor(LTCriticalSection* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			LTCriticalSection* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 56UL, *ptr, ldftn(LTCriticalSection.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
		*(A_0 + 48L) = 0;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x0002E6B8 File Offset: 0x0002DAB8
	internal unsafe static LTCriticalSection* {ctor}(LTCriticalSection* A_0)
	{
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		if (*(A_0 + 48L) == 0)
		{
			<Module>.InitializeCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
			*(A_0 + 48L) = 1;
		}
		return A_0;
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_PAINTDIBINFO>(_PAINTDIBINFO* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020_BMISTRUCT,struct\u0020_BMISTRUCT>(_BMISTRUCT* dest, _BMISTRUCT* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<unsigned\u0020int>(uint* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020_PAINTCALLBACKDATA,struct\u0020_PAINTCALLBACKDATA>(_PAINTCALLBACKDATA* dest, _PAINTCALLBACKDATA* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<void>(void* dest, int c, ulong count)
	{
		<Module>.L_MemorySet(dest, c, count);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00051B38 File Offset: 0x00050F38
	internal unsafe static int ManagedLoadLTCLR()
	{
		<Module>.?A0xcc0e6ed0.ModuleEnterCriticalSection();
		L_DllLoader<IColorConversionInternal> l_DllLoader = hLTCLR.Loader[0];
		if (l_DllLoader.IsLoaded() == 0)
		{
			if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1FC@MMOLHDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC@)) == 0)
			{
				<Module>.?A0xcc0e6ed0.ModuleLeaveCriticalSection();
				return -807;
			}
			if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@ENCJKBKJ@L_ClrConvert?$AA@)) == 0)
			{
				l_DllLoader.Unload();
				<Module>.?A0xcc0e6ed0.ModuleLeaveCriticalSection();
				return -807;
			}
		}
		<Module>.?A0xcc0e6ed0.ModuleLeaveCriticalSection();
		return 1;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00051BA0 File Offset: 0x00050FA0
	internal static void ManagedUnloadLTCLR()
	{
		<Module>.?A0xcc0e6ed0.ModuleEnterCriticalSection();
		hLTCLR.Loader[0].Unload();
		<Module>.?A0xcc0e6ed0.ModuleLeaveCriticalSection();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00051BC4 File Offset: 0x00050FC4
	internal unsafe static int CallClrConvert(void* ClrHandle, byte* pSrc, byte* pDst, int nWidth, int nHeight, int nInAlign, int nOutAlign)
	{
		return hLTCLR.Loader[0].TheObject.L_ClrConvert(ClrHandle, pSrc, pDst, nWidth, nHeight, nInAlign, nOutAlign);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPINFO3>(_BITMAPINFO3* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020_MAGGLASSPAINTOPTIONS,struct\u0020_MAGGLASSPAINTOPTIONS>(_MAGGLASSPAINTOPTIONS* dest, _MAGGLASSPAINTOPTIONS* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_MAGICWANDDATA>(_MAGICWANDDATA* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_METABITMAP>(_METABITMAP* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x0009FCCC File Offset: 0x0009F0CC
	internal unsafe static int L_CompareMemory<struct\u0020tagRGBQUAD,struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, tagRGBQUAD* src, ulong count)
	{
		return <Module>.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_DOCINFOW>(_DOCINFOW* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000DA RID: 218 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020int,int>(uint* dest, int* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000DB RID: 219 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_DEFRGNSTRUCT>(_DEFRGNSTRUCT* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020_RGNDATA,struct\u0020_RGNDATA>(_RGNDATA* dest, _RGNDATA* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020tagRECT,struct\u0020tagRECT>(tagRECT* dest, tagRECT* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x0009E95C File Offset: 0x0009DD5C
	internal unsafe static void L_MoveMemory<unsigned\u0020int,unsigned\u0020int>(uint* dest, uint* src, ulong count)
	{
		<Module>.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x0009FCCC File Offset: 0x0009F0CC
	internal unsafe static int L_CompareMemory<int,int>(int* dest, int* src, ulong count)
	{
		return <Module>.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020char,struct\u0020_RGNDATA>(byte* dest, _RGNDATA* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_RGNDATA>(_RGNDATA* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_LEADRGN>(_LEADRGN* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020tagRECT>(tagRECT* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<int>(int* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<int,int>(int* dest, int* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<void,void>(void* dest, void* src, ulong count)
	{
		<Module>.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_ROWPTR>(_ROWPTR* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020_BITMAPHANDLE,struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, _BITMAPHANDLE* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<struct\u0020_BITMAPHANDLEDATACALLBACKS,struct\u0020_BITMAPHANDLEDATACALLBACKS>(_BITMAPHANDLEDATACALLBACKS* dest, _BITMAPHANDLEDATACALLBACKS* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLEDATACALLBACKS>(_BITMAPHANDLEDATACALLBACKS* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x0007024C File Offset: 0x0006F64C
	internal unsafe static void* LongToPtr(int l)
	{
		return l;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0007025C File Offset: 0x0006F65C
	internal unsafe static int PtrToLong(void* p)
	{
		return p;
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x001135E0 File Offset: 0x001129E0
	internal static void ??__EpfnCreateDialogIndirect@@YMXXZ()
	{
		<Module>.pfnCreateDialogIndirect = <Module>.__unep@?CreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4@Z;
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<short,wchar_t>(short* dest, char* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x0007025C File Offset: 0x0006F65C
	internal unsafe static int HandleToLong(void* h)
	{
		return h;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x000720A0 File Offset: 0x000714A0
	internal unsafe static char* wcsstr(char* _Str, char* _SubStr)
	{
		return <Module>.wcsstr((char*)_Str, _SubStr);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x000720B4 File Offset: 0x000714B4
	internal unsafe static uint PtrToUlong(void* p)
	{
		return p;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000720C4 File Offset: 0x000714C4
	internal unsafe static long SendMessage(HWND__* hWnd, uint Msg, ulong wParam, long lParam)
	{
		return <Module>.SendMessageW(hWnd, Msg, wParam, lParam);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<__int64>(long* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x0007657C File Offset: 0x0007597C
	internal unsafe static CColorMatch* NewSingle<class\u0020CColorMatch>(int line, char* fileName, CColorMatch* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00076598 File Offset: 0x00075998
	internal unsafe static void DeleteSingle<class\u0020CColorMatch>(int line, char* fileName, CColorMatch* p)
	{
		if (p != null)
		{
			<Module>.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.CColorMatch.__delDtor(p, 1U);
		}
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060000FE RID: 254 RVA: 0x0009FCCC File Offset: 0x0009F0CC
	internal unsafe static int L_CompareMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		return <Module>.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0009E95C File Offset: 0x0009DD5C
	internal unsafe static void L_MoveMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		<Module>.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020tagICEXYZTRIPLE>(tagICEXYZTRIPLE* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_DISDISPATCH>(_DISDISPATCH* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<unsigned\u0020short>(ushort* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x0009DEFC File Offset: 0x0009D2FC
	internal unsafe static void* ULongToHandle(uint h)
	{
		return h;
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0009E95C File Offset: 0x0009DD5C
	internal unsafe static void L_MoveMemory<struct\u0020_BITMAPHANDLE,struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, _BITMAPHANDLE* src, ulong count)
	{
		<Module>.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0009EB60 File Offset: 0x0009DF60
	internal unsafe static void CheckEvalLicense()
	{
		$ArrayType$$$BY0BAE@_W $ArrayType$$$BY0BAE@_W;
		<Module>.GetModuleFileNameW(<Module>.g_hInstanceLEAD, (char*)(&$ArrayType$$$BY0BAE@_W), 260);
		*(<Module>.wcsrchr((char*)(&$ArrayType$$$BY0BAE@_W), '\\') + 2L) = 0;
		$ArrayType$$$BY0BAE@_W $ArrayType$$$BY0BAE@_W2;
		<Module>.wcscpy_s((char*)(&$ArrayType$$$BY0BAE@_W2), 260UL, (char*)(&$ArrayType$$$BY0BAE@_W));
		<Module>.wcscat_s((char*)(&$ArrayType$$$BY0BAE@_W2), 260UL, (char*)(&<Module>.??_C@_1BM@PIIBKIMB@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?4?$AAL?$AAI?$AAC?$AA?$AA@));
		$ArrayType$$$BY0EAAA@_W $ArrayType$$$BY0EAAA@_W;
		<Module>.L_MemorySet((void*)(&$ArrayType$$$BY0EAAA@_W), 0, 32768UL);
		<Module>.ModuleEnterCriticalSection();
		$ArrayType$$$BY0BAE@_W $ArrayType$$$BY0BAE@_W3;
		<Module>.wcscpy_s((char*)(&$ArrayType$$$BY0BAE@_W3), 260UL, (char*)(&$ArrayType$$$BY0BAE@_W));
		<Module>.wcscat_s((char*)(&$ArrayType$$$BY0BAE@_W3), 260UL, (char*)(&<Module>.??_C@_1CE@KDBDDAGO@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?4?$AAL?$AAI?$AAC?$AA?4?$AAK?$AAE?$AAY?$AA?$AA@));
		method _unep@?L_OsOpen@@$$J0YAPEAUL_HFILE__@@PEA_WHHPEAX@Z = <Module>.__unep@?L_OsOpen@@$$J0YAPEAUL_HFILE__@@PEA_WHHPEAX@Z;
		method _unep@?L_OsRead@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z = <Module>.__unep@?L_OsRead@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z;
		method _unep@?L_OsWrite@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z = <Module>.__unep@?L_OsWrite@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z;
		method _unep@?L_OsSeek@@$$J0YA_JPEAUL_HFILE__@@_JHPEAX@Z = <Module>.__unep@?L_OsSeek@@$$J0YA_JPEAUL_HFILE__@@_JHPEAX@Z;
		method _unep@?L_OsClose@@$$J0YAHPEAUL_HFILE__@@PEAX@Z = <Module>.__unep@?L_OsClose@@$$J0YAHPEAUL_HFILE__@@PEAX@Z;
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		void* ptr4 = null;
		void* ptr5 = null;
		<Module>.L_FilterIO(&_unep@?L_OsOpen@@$$J0YAPEAUL_HFILE__@@PEA_WHHPEAX@Z, &_unep@?L_OsRead@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z, &_unep@?L_OsWrite@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z, &_unep@?L_OsSeek@@$$J0YA_JPEAUL_HFILE__@@_JHPEAX@Z, &_unep@?L_OsClose@@$$J0YAHPEAUL_HFILE__@@PEAX@Z, &ptr, &ptr2, &ptr3, &ptr4, &ptr5);
		L_HFILE__* ptr6 = <Module>.L_RedirectedOpen((char*)(&$ArrayType$$$BY0BAE@_W3), 0, 256);
		$ArrayType$$$BY0EAAA@E $ArrayType$$$BY0EAAA@E;
		<Module>.L_MemorySet((void*)(&$ArrayType$$$BY0EAAA@E), 0, 16384UL);
		int num;
		if (ptr6 != -1L)
		{
			<Module>.L_RedirectedRead(ptr6, (byte*)(&$ArrayType$$$BY0EAAA@E), 16384U);
			<Module>.L_RedirectedClose(ptr6);
			<Module>.MultiByteToWideChar(0U, 0, (sbyte*)(&$ArrayType$$$BY0EAAA@E), 16384, (char*)(&$ArrayType$$$BY0EAAA@_W), 16384);
			num = <Module>.L_SetLicenseFile((char*)(&$ArrayType$$$BY0BAE@_W2), (char*)(&$ArrayType$$$BY0EAAA@_W));
		}
		else
		{
			<Module>.DecryptString((char*)(&$ArrayType$$$BY0EAAA@_W), (char*)(&<Module>.?A0xaa92eea2.aDefaultDevKey));
			num = <Module>.L_SetLicenseFile((char*)(&$ArrayType$$$BY0BAE@_W2), (char*)(&$ArrayType$$$BY0EAAA@_W));
		}
		<Module>.L_FilterIO(&_unep@?L_OsOpen@@$$J0YAPEAUL_HFILE__@@PEA_WHHPEAX@Z, &_unep@?L_OsRead@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z, &_unep@?L_OsWrite@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z, &_unep@?L_OsSeek@@$$J0YA_JPEAUL_HFILE__@@_JHPEAX@Z, &_unep@?L_OsClose@@$$J0YAHPEAUL_HFILE__@@PEAX@Z, &ptr, &ptr2, &ptr3, &ptr4, &ptr5);
		<Module>.ModuleLeaveCriticalSection();
		if (num == 1 && <Module>.g_bIsEvalLicense == 0)
		{
			<Module>.?A0xaa92eea2.L_IntResetLicense();
		}
		<Module>.wcscpy_s((char*)(&<Module>.?A0xaa92eea2.g_LastDevKey), 1024UL, (char*)(&<Module>.??_C@_11LOCGONAA@?$AA?$AA@));
		<Module>.?A0xaa92eea2.g_LastDevKeyLen = 0U;
	}

	// Token: 0x0600010C RID: 268 RVA: 0x0009ECF4 File Offset: 0x0009E0F4
	internal static void CheckDefaultLicense()
	{
		if (<Module>.g_bHasLicense == 0)
		{
			<Module>.?A0xaa92eea2.CheckEvalLicense();
			LeadtoolsConfigReader.GetInstance();
		}
	}

	// Token: 0x0600010D RID: 269 RVA: 0x0009FC94 File Offset: 0x0009F094
	internal unsafe static int wcscpy_s<260>($ArrayType$$$BY0BAE@_W* _Dest, char* _Source)
	{
		return <Module>.wcscpy_s(_Dest, 260UL, _Source);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x0009FCB0 File Offset: 0x0009F0B0
	internal unsafe static int wcscat_s<260>($ArrayType$$$BY0BAE@_W* _Dest, char* _Source)
	{
		return <Module>.wcscat_s(_Dest, 260UL, _Source);
	}

	// Token: 0x0600010F RID: 271 RVA: 0x0009FCCC File Offset: 0x0009F0CC
	internal unsafe static int L_CompareMemory<wchar_t,wchar_t>(char* dest, char* src, ulong count)
	{
		return <Module>.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x0009FCCC File Offset: 0x0009F0CC
	internal unsafe static int L_CompareMemory<void,void>(void* dest, void* src, ulong count)
	{
		return <Module>.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0009FD1C File Offset: 0x0009F11C
	internal unsafe static char* wcsrchr(char* _Str, [MarshalAs(UnmanagedType.U2)] char _Ch)
	{
		return <Module>.wcsrchr((char*)_Str, _Ch);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_OPTPALSTRUCT>(_OPTPALSTRUCT* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_COLORGROUP>(_COLORGROUP* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x0009E95C File Offset: 0x0009DD5C
	internal unsafe static void L_MoveMemory<struct\u0020tagRGBQUAD,struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, tagRGBQUAD* src, ulong count)
	{
		<Module>.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x000A5254 File Offset: 0x000A4654
	internal unsafe static int DeleteFile(char* lpFileName)
	{
		return <Module>.DeleteFileW(lpFileName);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000A5268 File Offset: 0x000A4668
	internal unsafe static uint GetTempFileName(char* lpPathName, char* lpPrefixString, uint uUnique, char* lpTempFileName)
	{
		return <Module>.GetTempFileNameW(lpPathName, lpPrefixString, uUnique, lpTempFileName);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<wchar_t,wchar_t>(char* dest, char* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020char,struct\u0020tagRGBQUAD>(byte* dest, tagRGBQUAD* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<float,float>(float* dest, float* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<short,short>(short* dest, short* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x000BEF24 File Offset: 0x000BE324
	internal unsafe static void L_CopyMemory<unsigned\u0020int,unsigned\u0020int>(uint* dest, uint* src, ulong count)
	{
		<Module>.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<unsigned\u0020char\u0020*>(byte** dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_ENCRYPTTABLE>(_ENCRYPTTABLE* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x000DC098 File Offset: 0x000DB498
	internal unsafe static int LoadSuperCmpFilter(int nFilter)
	{
		<Module>.ModuleEnterCriticalSection();
		L_DllLoader<ICodecLoadSaveBuffer> l_DllLoader = CmpFilterDispatchClass.g_aFilters[nFilter];
		char* ptr;
		char* ptr2;
		char* ptr3;
		if (nFilter == 0)
		{
			ptr = (char*)(&<Module>.??_C@_1DM@NNJMMGFL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAp?$AA?4?$AAC?$AAm?$AAp?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@);
			ptr2 = (char*)(&<Module>.??_C@_1CK@FLAKMDMK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAp?$AA?$AA@);
			ptr3 = (char*)(&<Module>.??_C@_1DE@IPLLNGFJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@);
		}
		else
		{
			ptr = (char*)(&<Module>.??_C@_1DM@GCNMNOOK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAF?$AAa?$AAx?$AA?4?$AAF?$AAa?$AAx?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@);
			ptr2 = (char*)(&<Module>.??_C@_1CK@KBJMCFDK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAF?$AAa?$AAx?$AA?$AA@);
			ptr3 = (char*)(&<Module>.??_C@_1DE@PPDKHKEA@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAF?$AAa?$AAx?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@);
		}
		if (l_DllLoader.Load(ptr3, ptr2, ptr) == 0)
		{
			<Module>.ModuleLeaveCriticalSection();
			return (nFilter == 0) ? -356 : -357;
		}
		int num = l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0O@NJAILEFF@fltLoadBuffer?$AA@));
		if (num == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0O@POMEJLMN@fltSaveBuffer?$AA@)) == 0)
		{
			l_DllLoader.Unload();
			<Module>.ModuleLeaveCriticalSection();
			return (nFilter == 0) ? -356 : -357;
		}
		<Module>.ModuleLeaveCriticalSection();
		return 1;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x000DC154 File Offset: 0x000DB554
	internal static void UnloadSuperCmpFilter(int nFilter)
	{
		<Module>.ModuleEnterCriticalSection();
		CmpFilterDispatchClass.g_aFilters[nFilter].Unload();
		<Module>.ModuleLeaveCriticalSection();
	}

	// Token: 0x0600012A RID: 298 RVA: 0x000DC178 File Offset: 0x000DB578
	internal unsafe static int IsSuperCompressedFiltersOk(int filter)
	{
		return CmpFilterDispatchClass.g_aFilters[filter].IsFunctionOk((sbyte*)(&<Module>.??_C@_0O@NJAILEFF@fltLoadBuffer?$AA@));
	}

	// Token: 0x0600012B RID: 299 RVA: 0x000DC198 File Offset: 0x000DB598
	internal unsafe static int CallSuperCompressedLoadBuffer(int filter, byte* pInput, ulong nLength, byte* pOutput, int nFormat, int nWidth, int nHeight, uint nBitsPerPixel, void* pLeadHdr, uint uFlags)
	{
		return CmpFilterDispatchClass.g_aFilters[filter].TheObject.fltLoadBuffer(pInput, nLength, pOutput, nFormat, nWidth, nHeight, nBitsPerPixel, pLeadHdr, uFlags);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000DC1C8 File Offset: 0x000DB5C8
	internal unsafe static int CallSuperCompressedSaveBuffer(int filter, byte* pInput, tagBITMAPINFOHEADER* pbiInput, byte* pOutput, ulong* pdwSize, int nQFactor, uint uFlags, uint nFormat, byte* pTopBuffer, int nTopBufferHeight)
	{
		return CmpFilterDispatchClass.g_aFilters[filter].TheObject.fltSaveBuffer(pInput, (void*)pbiInput, pOutput, pdwSize, nQFactor, uFlags, nFormat, pTopBuffer, nTopBufferHeight);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000DD094 File Offset: 0x000DC494
	internal unsafe static int Managed_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		Thread thread = new Thread(new ParameterizedThreadStart(MyManagedThreadSink.DoWork));
		IntPtr intPtr = new IntPtr((void*)pData);
		thread.Start(intPtr);
		return 1;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000DD1D4 File Offset: 0x000DC5D4
	internal unsafe static int MessageBox(HWND__* hWnd, char* lpText, char* lpCaption, uint uType)
	{
		return <Module>.MessageBoxW(hWnd, lpText, lpCaption, uType);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x001135F8 File Offset: 0x001129F8
	internal static void ??__E?A0x9dc49298@g_InitLEADTOOLSKernelClass@@YMXXZ()
	{
		<Module>.InitLEADTOOLSKernelClass.{ctor}(ref <Module>.?A0x9dc49298.g_InitLEADTOOLSKernelClass);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00113610 File Offset: 0x00112A10
	internal unsafe static void ??__E?A0x90fa9cd7@_myCriticalSection@@YMXXZ()
	{
		if (*(ref <Module>.?A0x90fa9cd7._myCriticalSection + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x90fa9cd7._myCriticalSection + 8);
			*(ref <Module>.?A0x90fa9cd7._myCriticalSection + 48) = 1;
		}
		<Module>._atexit_m(ldftn(?A0x90fa9cd7.??__F?A0x90fa9cd7@_myCriticalSection@@YMXXZ));
	}

	// Token: 0x06000132 RID: 306 RVA: 0x001139C0 File Offset: 0x00112DC0
	internal unsafe static void ??__F?A0x90fa9cd7@_myCriticalSection@@YMXXZ()
	{
		<Module>.?A0x90fa9cd7._myCriticalSection = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(ref <Module>.?A0x90fa9cd7._myCriticalSection + 8);
		*(ref <Module>.?A0x90fa9cd7._myCriticalSection + 48) = 0;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0001AB08 File Offset: 0x00019F08
	internal unsafe static sbyte* L_ChrMemory<char>(sbyte* dest, int c, ulong count)
	{
		return <Module>.L_MemoryChr((void*)dest, c, count);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_OSVERSIONINFOEXW>(_OSVERSIONINFOEXW* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_VERSIONINFO>(_VERSIONINFO* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0002E520 File Offset: 0x0002D920
	internal unsafe static void L_SetMemory<struct\u0020_DITHERDATA>(_DITHERDATA* dest, int c, ulong count)
	{
		<Module>.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x0009FCCC File Offset: 0x0009F0CC
	internal unsafe static int L_CompareMemory<unsigned\u0020char,struct\u0020tagRGBQUAD>(byte* dest, tagRGBQUAD* src, ulong count)
	{
		return <Module>.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00098E78 File Offset: 0x00098278
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00109FEC File Offset: 0x001093EC
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x0600013D RID: 317 RVA: 0x00109E40 File Offset: 0x00109240
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x0600013E RID: 318 RVA: 0x00109E54 File Offset: 0x00109254
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x0600013F RID: 319 RVA: 0x0010B510 File Offset: 0x0010A910
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x06000140 RID: 320 RVA: 0x0010C03A File Offset: 0x0010B43A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x06000141 RID: 321 RVA: 0x0010C028 File Offset: 0x0010B428
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x06000142 RID: 322 RVA: 0x0010C034 File Offset: 0x0010B434
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x06000143 RID: 323 RVA: 0x0010C022 File Offset: 0x0010B422
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x06000144 RID: 324 RVA: 0x0010C02E File Offset: 0x0010B42E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x06000145 RID: 325 RVA: 0x0010C01C File Offset: 0x0010B41C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x06000146 RID: 326 RVA: 0x0010BFAA File Offset: 0x0010B3AA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x06000147 RID: 327 RVA: 0x00109F08 File Offset: 0x00109308
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void terminate();

	// Token: 0x06000148 RID: 328 RVA: 0x00109D4C File Offset: 0x0010914C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x06000149 RID: 329 RVA: 0x00109E3A File Offset: 0x0010923A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x0600014A RID: 330 RVA: 0x00109E34 File Offset: 0x00109234
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x0600014B RID: 331 RVA: 0x0010BE74 File Offset: 0x0010B274
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern locale.facet* _Decref(locale.facet*);

	// Token: 0x0600014C RID: 332 RVA: 0x0010B582 File Offset: 0x0010A982
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>* {ctor}(basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>*, basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>*);

	// Token: 0x0600014D RID: 333 RVA: 0x0010B57C File Offset: 0x0010A97C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void {dtor}(basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>*);

	// Token: 0x0600014E RID: 334 RVA: 0x0010B576 File Offset: 0x0010A976
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern sbyte* c_str(basic_string<char,std::char_traits<char>,std::allocator<char>\u0020>*);

	// Token: 0x0600014F RID: 335 RVA: 0x0010B5DE File Offset: 0x0010A9DE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* @new(ulong);

	// Token: 0x06000150 RID: 336 RVA: 0x00109B3A File Offset: 0x00108F3A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete(void*);

	// Token: 0x06000151 RID: 337 RVA: 0x0010B5F6 File Offset: 0x0010A9F6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x06000152 RID: 338 RVA: 0x0010BE80 File Offset: 0x0010B280
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _Lockit_ctor(int);

	// Token: 0x06000153 RID: 339 RVA: 0x0010BE7A File Offset: 0x0010B27A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _Lockit_dtor(int);

	// Token: 0x06000154 RID: 340 RVA: 0x0010B5EA File Offset: 0x0010A9EA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern exception* {ctor}(exception*, exception*);

	// Token: 0x06000155 RID: 341 RVA: 0x0010B5CC File Offset: 0x0010A9CC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void {dtor}(exception*);

	// Token: 0x06000156 RID: 342 RVA: 0x0010BFB0 File Offset: 0x0010B3B0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void abort();

	// Token: 0x06000157 RID: 343 RVA: 0x0010BFB6 File Offset: 0x0010B3B6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x06000158 RID: 344 RVA: 0x0010BDC0 File Offset: 0x0010B1C0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int RegCloseKey(HKEY__*);

	// Token: 0x06000159 RID: 345 RVA: 0x0010BDBA File Offset: 0x0010B1BA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int RegOpenKeyExA(HKEY__*, sbyte*, uint, uint, HKEY__**);

	// Token: 0x0600015A RID: 346 RVA: 0x0010BE9E File Offset: 0x0010B29E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void __CxxUnregisterExceptionObject(void*, int);

	// Token: 0x0600015B RID: 347 RVA: 0x0010BE98 File Offset: 0x0010B298
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int __CxxQueryExceptionSize();

	// Token: 0x0600015C RID: 348 RVA: 0x0010BE92 File Offset: 0x0010B292
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxDetectRethrow(void*);

	// Token: 0x0600015D RID: 349 RVA: 0x0010BE8C File Offset: 0x0010B28C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxRegisterExceptionObject(void*, void*);

	// Token: 0x0600015E RID: 350 RVA: 0x0010BE86 File Offset: 0x0010B286
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxExceptionFilter(void*, void*, int, void*);

	// Token: 0x0600015F RID: 351 RVA: 0x0010B7FC File Offset: 0x0010ABFC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void GlobalMemoryStatus(_MEMORYSTATUS*);

	// Token: 0x06000160 RID: 352 RVA: 0x0010BEC4 File Offset: 0x0010B2C4
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* new[](ulong, nothrow_t*);

	// Token: 0x06000161 RID: 353 RVA: 0x0010BEA4 File Offset: 0x0010B2A4
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* @new(ulong, nothrow_t*);

	// Token: 0x06000162 RID: 354 RVA: 0x0010BECC File Offset: 0x0010B2CC
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void delete(void*, nothrow_t*);

	// Token: 0x06000163 RID: 355 RVA: 0x0010BED2 File Offset: 0x0010B2D2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcsncpy_s(char*, ulong, char*, ulong);

	// Token: 0x06000164 RID: 356 RVA: 0x001096EE File Offset: 0x00108AEE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int _purecall();

	// Token: 0x06000165 RID: 357 RVA: 0x0010BB44 File Offset: 0x0010AF44
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* SetWinMetaFileBits(uint, byte*, HDC__*, tagMETAFILEPICT*);

	// Token: 0x06000166 RID: 358 RVA: 0x0010BB3E File Offset: 0x0010AF3E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetMetaFileBitsEx(HMETAFILE__*, uint, void*);

	// Token: 0x06000167 RID: 359 RVA: 0x0010BB38 File Offset: 0x0010AF38
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* CopyEnhMetaFileW(HENHMETAFILE__*, char*);

	// Token: 0x06000168 RID: 360 RVA: 0x0010BB32 File Offset: 0x0010AF32
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteMetaFile(HMETAFILE__*);

	// Token: 0x06000169 RID: 361 RVA: 0x0010BB2C File Offset: 0x0010AF2C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteEnhMetaFile(HENHMETAFILE__*);

	// Token: 0x0600016A RID: 362 RVA: 0x0010BB26 File Offset: 0x0010AF26
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetEnhMetaFileBits(HENHMETAFILE__*, uint, byte*);

	// Token: 0x0600016B RID: 363 RVA: 0x0010B802 File Offset: 0x0010AC02
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetFilePointerEx(void*, _LARGE_INTEGER, _LARGE_INTEGER*, uint);

	// Token: 0x0600016C RID: 364 RVA: 0x0010B976 File Offset: 0x0010AD76
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long DispatchMessageW(tagMSG*);

	// Token: 0x0600016D RID: 365 RVA: 0x0010B970 File Offset: 0x0010AD70
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int TranslateMessage(tagMSG*);

	// Token: 0x0600016E RID: 366 RVA: 0x0010B96A File Offset: 0x0010AD6A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PeekMessageW(tagMSG*, HWND__*, uint, uint, uint);

	// Token: 0x0600016F RID: 367 RVA: 0x0010B964 File Offset: 0x0010AD64
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint MsgWaitForMultipleObjects(uint, void**, int, uint, uint);

	// Token: 0x06000170 RID: 368 RVA: 0x00024A00 File Offset: 0x00023E00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_AreClose(double, double);

	// Token: 0x06000171 RID: 369 RVA: 0x00024A60 File Offset: 0x00023E60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_LessThan(double, double);

	// Token: 0x06000172 RID: 370 RVA: 0x00024A90 File Offset: 0x00023E90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_GreaterThan(double, double);

	// Token: 0x06000173 RID: 371 RVA: 0x00024AC0 File Offset: 0x00023EC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_LessThanOrClose(double, double);

	// Token: 0x06000174 RID: 372 RVA: 0x00024AF0 File Offset: 0x00023EF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_GreaterThanOrClose(double, double);

	// Token: 0x06000175 RID: 373 RVA: 0x00024B20 File Offset: 0x00023F20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_IsOne(double);

	// Token: 0x06000176 RID: 374 RVA: 0x00024B50 File Offset: 0x00023F50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_IsZero(double);

	// Token: 0x06000177 RID: 375 RVA: 0x00024B70 File Offset: 0x00023F70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Double_AreClosePoints(L_POINTD*, L_POINTD*);

	// Token: 0x06000178 RID: 376 RVA: 0x00024BD0 File Offset: 0x00023FD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Double_AreCloseSizes(L_SIZED*, L_SIZED*);

	// Token: 0x06000179 RID: 377 RVA: 0x00024C30 File Offset: 0x00024030
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Double_AreCloseRects(L_RECTD*, L_RECTD*);

	// Token: 0x0600017A RID: 378 RVA: 0x00024D00 File Offset: 0x00024100
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_IsBetweenZeroAndOne(double);

	// Token: 0x0600017B RID: 379 RVA: 0x00024D60 File Offset: 0x00024160
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_DoubleToInt(double);

	// Token: 0x0600017C RID: 380 RVA: 0x00024D90 File Offset: 0x00024190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Double_RectHasNaN(L_RECTD*);

	// Token: 0x0600017D RID: 381 RVA: 0x00024DF0 File Offset: 0x000241F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_IsNaN(double);

	// Token: 0x0600017E RID: 382 RVA: 0x00024E00 File Offset: 0x00024200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_Double_IsInfinity(double);

	// Token: 0x0600017F RID: 383 RVA: 0x00024E10 File Offset: 0x00024210
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern double L_Double_NormalizeAngle(double);

	// Token: 0x06000180 RID: 384 RVA: 0x0010BEDE File Offset: 0x0010B2DE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int _finite(double);

	// Token: 0x06000181 RID: 385 RVA: 0x0010BED8 File Offset: 0x0010B2D8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int _isnan(double);

	// Token: 0x06000182 RID: 386 RVA: 0x00025100 File Offset: 0x00024500
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Identity(L_MATRIX*);

	// Token: 0x06000183 RID: 387 RVA: 0x00025150 File Offset: 0x00024550
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Set(L_MATRIX*, double, double, double, double, double, double);

	// Token: 0x06000184 RID: 388 RVA: 0x000251A0 File Offset: 0x000245A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Matrix_IsIdentity(L_MATRIX*);

	// Token: 0x06000185 RID: 389 RVA: 0x00025210 File Offset: 0x00024610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_Determinant(L_MATRIX*);

	// Token: 0x06000186 RID: 390 RVA: 0x00025250 File Offset: 0x00024650
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Matrix_HasInverse(L_MATRIX*);

	// Token: 0x06000187 RID: 391 RVA: 0x00025290 File Offset: 0x00024690
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_GetM11(L_MATRIX*);

	// Token: 0x06000188 RID: 392 RVA: 0x000252B0 File Offset: 0x000246B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SetM11(L_MATRIX*, double);

	// Token: 0x06000189 RID: 393 RVA: 0x000252F0 File Offset: 0x000246F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_GetM12(L_MATRIX*);

	// Token: 0x0600018A RID: 394 RVA: 0x00025310 File Offset: 0x00024710
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SetM12(L_MATRIX*, double);

	// Token: 0x0600018B RID: 395 RVA: 0x00025350 File Offset: 0x00024750
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_GetM21(L_MATRIX*);

	// Token: 0x0600018C RID: 396 RVA: 0x00025370 File Offset: 0x00024770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SetM21(L_MATRIX*, double);

	// Token: 0x0600018D RID: 397 RVA: 0x000253B0 File Offset: 0x000247B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_GetM22(L_MATRIX*);

	// Token: 0x0600018E RID: 398 RVA: 0x000253D0 File Offset: 0x000247D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SetM22(L_MATRIX*, double);

	// Token: 0x0600018F RID: 399 RVA: 0x00025410 File Offset: 0x00024810
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_GetOffsetX(L_MATRIX*);

	// Token: 0x06000190 RID: 400 RVA: 0x00025430 File Offset: 0x00024830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SetOffsetX(L_MATRIX*, double);

	// Token: 0x06000191 RID: 401 RVA: 0x00025470 File Offset: 0x00024870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_Matrix_GetOffsetY(L_MATRIX*);

	// Token: 0x06000192 RID: 402 RVA: 0x00025490 File Offset: 0x00024890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SetOffsetY(L_MATRIX*, double);

	// Token: 0x06000193 RID: 403 RVA: 0x000254D0 File Offset: 0x000248D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Multiply(L_MATRIX*, L_MATRIX*, L_MATRIX*);

	// Token: 0x06000194 RID: 404 RVA: 0x00025530 File Offset: 0x00024930
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Append(L_MATRIX*, L_MATRIX*);

	// Token: 0x06000195 RID: 405 RVA: 0x00025590 File Offset: 0x00024990
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Prepend(L_MATRIX*, L_MATRIX*);

	// Token: 0x06000196 RID: 406 RVA: 0x000255F0 File Offset: 0x000249F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Rotate(L_MATRIX*, double);

	// Token: 0x06000197 RID: 407 RVA: 0x000256F0 File Offset: 0x00024AF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_RotatePrepend(L_MATRIX*, double);

	// Token: 0x06000198 RID: 408 RVA: 0x000257F0 File Offset: 0x00024BF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_RotateAt(L_MATRIX*, double, double, double);

	// Token: 0x06000199 RID: 409 RVA: 0x000258F0 File Offset: 0x00024CF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_RotateAtPrepend(L_MATRIX*, double, double, double);

	// Token: 0x0600019A RID: 410 RVA: 0x000259F0 File Offset: 0x00024DF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Scale(L_MATRIX*, double, double);

	// Token: 0x0600019B RID: 411 RVA: 0x00025AA0 File Offset: 0x00024EA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_ScalePrepend(L_MATRIX*, double, double);

	// Token: 0x0600019C RID: 412 RVA: 0x00025B50 File Offset: 0x00024F50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_ScaleAt(L_MATRIX*, double, double, double, double);

	// Token: 0x0600019D RID: 413 RVA: 0x00025C10 File Offset: 0x00025010
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_ScaleAtPrepend(L_MATRIX*, double, double, double, double);

	// Token: 0x0600019E RID: 414 RVA: 0x00025CD0 File Offset: 0x000250D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Skew(L_MATRIX*, double, double);

	// Token: 0x0600019F RID: 415 RVA: 0x00025E00 File Offset: 0x00025200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_SkewPrepend(L_MATRIX*, double, double);

	// Token: 0x060001A0 RID: 416 RVA: 0x00025F30 File Offset: 0x00025330
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_Translate(L_MATRIX*, double, double);

	// Token: 0x060001A1 RID: 417 RVA: 0x00025F90 File Offset: 0x00025390
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_TranslatePrepend(L_MATRIX*, double, double);

	// Token: 0x060001A2 RID: 418 RVA: 0x00026040 File Offset: 0x00025440
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_TransformPoint(L_MATRIX*, L_POINTD*);

	// Token: 0x060001A3 RID: 419 RVA: 0x00026110 File Offset: 0x00025510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_TransformVector(L_MATRIX*, L_POINTD*);

	// Token: 0x060001A4 RID: 420 RVA: 0x00026180 File Offset: 0x00025580
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_TransformPoints(L_MATRIX*, L_POINTD*, uint);

	// Token: 0x060001A5 RID: 421 RVA: 0x000261D0 File Offset: 0x000255D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Matrix_TransformRect(L_MATRIX*, L_RECTD*);

	// Token: 0x060001A6 RID: 422 RVA: 0x000261E0 File Offset: 0x000255E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Matrix_Invert(L_MATRIX*);

	// Token: 0x060001A7 RID: 423 RVA: 0x000263C0 File Offset: 0x000257C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Matrix_IsEqual(L_MATRIX*, L_MATRIX*);

	// Token: 0x060001A8 RID: 424 RVA: 0x00026BB0 File Offset: 0x00025FB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Point_IsEmpty(tagPOINT*);

	// Token: 0x060001A9 RID: 425 RVA: 0x00026BD0 File Offset: 0x00025FD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Point_Make(tagPOINT*, int, int);

	// Token: 0x060001AA RID: 426 RVA: 0x00026BE0 File Offset: 0x00025FE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Point_Empty(tagPOINT*);

	// Token: 0x060001AB RID: 427 RVA: 0x00026BF0 File Offset: 0x00025FF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Point_IsEqual(tagPOINT*, tagPOINT*);

	// Token: 0x060001AC RID: 428 RVA: 0x00026C10 File Offset: 0x00026010
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Point_ToPointD(tagPOINT*, L_POINTD*);

	// Token: 0x060001AD RID: 429 RVA: 0x00026C30 File Offset: 0x00026030
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Size_Make(tagSIZE*, int, int);

	// Token: 0x060001AE RID: 430 RVA: 0x00026C40 File Offset: 0x00026040
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Size_Empty(tagSIZE*);

	// Token: 0x060001AF RID: 431 RVA: 0x00026C50 File Offset: 0x00026050
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Size_IsEmpty(tagSIZE*);

	// Token: 0x060001B0 RID: 432 RVA: 0x00026C70 File Offset: 0x00026070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Size_IsEqual(tagSIZE*, tagSIZE*);

	// Token: 0x060001B1 RID: 433 RVA: 0x00026C90 File Offset: 0x00026090
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Size_ToSizeD(tagSIZE*, L_SIZED*);

	// Token: 0x060001B2 RID: 434 RVA: 0x00026CB0 File Offset: 0x000260B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Make(tagRECT*, int, int, int, int);

	// Token: 0x060001B3 RID: 435 RVA: 0x00026CD0 File Offset: 0x000260D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_FromLTRB(tagRECT*, int, int, int, int);

	// Token: 0x060001B4 RID: 436 RVA: 0x00026D20 File Offset: 0x00026120
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Empty(tagRECT*);

	// Token: 0x060001B5 RID: 437 RVA: 0x00026D30 File Offset: 0x00026130
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_IsEmpty(tagRECT*);

	// Token: 0x060001B6 RID: 438 RVA: 0x00026D50 File Offset: 0x00026150
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_IsEqual(tagRECT*, tagRECT*);

	// Token: 0x060001B7 RID: 439 RVA: 0x00026D80 File Offset: 0x00026180
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_Width(tagRECT*);

	// Token: 0x060001B8 RID: 440 RVA: 0x00026D90 File Offset: 0x00026190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_Height(tagRECT*);

	// Token: 0x060001B9 RID: 441 RVA: 0x00026DA0 File Offset: 0x000261A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_TopLeft(tagRECT*, tagPOINT*);

	// Token: 0x060001BA RID: 442 RVA: 0x00026DB0 File Offset: 0x000261B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_TopRight(tagRECT*, tagPOINT*);

	// Token: 0x060001BB RID: 443 RVA: 0x00026DC0 File Offset: 0x000261C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_BottomRight(tagRECT*, tagPOINT*);

	// Token: 0x060001BC RID: 444 RVA: 0x00026DD0 File Offset: 0x000261D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_BottomLeft(tagRECT*, tagPOINT*);

	// Token: 0x060001BD RID: 445 RVA: 0x00026DE0 File Offset: 0x000261E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Location(tagRECT*, tagPOINT*);

	// Token: 0x060001BE RID: 446 RVA: 0x00026DF0 File Offset: 0x000261F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Size(tagRECT*, tagSIZE*);

	// Token: 0x060001BF RID: 447 RVA: 0x00026E10 File Offset: 0x00026210
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_ContainsPoint(tagRECT*, tagPOINT*);

	// Token: 0x060001C0 RID: 448 RVA: 0x00026E40 File Offset: 0x00026240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_ContainsRect(tagRECT*, tagRECT*);

	// Token: 0x060001C1 RID: 449 RVA: 0x00026E70 File Offset: 0x00026270
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Inflate(tagRECT*, tagSIZE*);

	// Token: 0x060001C2 RID: 450 RVA: 0x00026E90 File Offset: 0x00026290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Intersect(tagRECT*, tagRECT*, tagRECT*);

	// Token: 0x060001C3 RID: 451 RVA: 0x00026F00 File Offset: 0x00026300
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Rect_IntersectsWith(tagRECT*, tagRECT*);

	// Token: 0x060001C4 RID: 452 RVA: 0x00026F30 File Offset: 0x00026330
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Union(tagRECT*, tagRECT*, tagRECT*);

	// Token: 0x060001C5 RID: 453 RVA: 0x00026FB0 File Offset: 0x000263B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_Offset(tagRECT*, tagSIZE*);

	// Token: 0x060001C6 RID: 454 RVA: 0x00026FD0 File Offset: 0x000263D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Rect_ToRectD(tagRECT*, L_RECTD*);

	// Token: 0x060001C7 RID: 455 RVA: 0x00027040 File Offset: 0x00026440
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_PointD_Make(L_POINTD*, double, double);

	// Token: 0x060001C8 RID: 456 RVA: 0x00027050 File Offset: 0x00026450
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_PointD_Empty(L_POINTD*);

	// Token: 0x060001C9 RID: 457 RVA: 0x00027070 File Offset: 0x00026470
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PointD_IsEmpty(L_POINTD*);

	// Token: 0x060001CA RID: 458 RVA: 0x000270B0 File Offset: 0x000264B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PointD_IsEqual(L_POINTD*, L_POINTD*);

	// Token: 0x060001CB RID: 459 RVA: 0x00027120 File Offset: 0x00026520
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_PointD_Multiply(L_POINTD*, L_MATRIX*);

	// Token: 0x060001CC RID: 460 RVA: 0x00027130 File Offset: 0x00026530
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_PointD_ToPoint(L_POINTD*, tagPOINT*);

	// Token: 0x060001CD RID: 461 RVA: 0x000271C0 File Offset: 0x000265C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SizeD_Make(L_SIZED*, double, double);

	// Token: 0x060001CE RID: 462 RVA: 0x000271D0 File Offset: 0x000265D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SizeD_Empty(L_SIZED*);

	// Token: 0x060001CF RID: 463 RVA: 0x000271F0 File Offset: 0x000265F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SizeD_IsEmpty(L_SIZED*);

	// Token: 0x060001D0 RID: 464 RVA: 0x00027220 File Offset: 0x00026620
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SizeD_IsEqual(L_SIZED*, L_SIZED*);

	// Token: 0x060001D1 RID: 465 RVA: 0x000272B0 File Offset: 0x000266B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SizeD_ToSize(L_SIZED*, tagSIZE*);

	// Token: 0x060001D2 RID: 466 RVA: 0x00027320 File Offset: 0x00026720
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Make(L_RECTD*, double, double, double, double);

	// Token: 0x060001D3 RID: 467 RVA: 0x00027340 File Offset: 0x00026740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_FromLTRB(L_RECTD*, double, double, double, double);

	// Token: 0x060001D4 RID: 468 RVA: 0x00027390 File Offset: 0x00026790
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Empty(L_RECTD*);

	// Token: 0x060001D5 RID: 469 RVA: 0x000273C0 File Offset: 0x000267C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectD_IsEmpty(L_RECTD*);

	// Token: 0x060001D6 RID: 470 RVA: 0x000273F0 File Offset: 0x000267F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectD_IsEqual(L_RECTD*, L_RECTD*);

	// Token: 0x060001D7 RID: 471 RVA: 0x00027440 File Offset: 0x00026840
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_RectD_Left(L_RECTD*);

	// Token: 0x060001D8 RID: 472 RVA: 0x00027460 File Offset: 0x00026860
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_RectD_Right(L_RECTD*);

	// Token: 0x060001D9 RID: 473 RVA: 0x00027480 File Offset: 0x00026880
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_RectD_Top(L_RECTD*);

	// Token: 0x060001DA RID: 474 RVA: 0x000274A0 File Offset: 0x000268A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern double L_RectD_Bottom(L_RECTD*);

	// Token: 0x060001DB RID: 475 RVA: 0x000274C0 File Offset: 0x000268C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_TopLeft(L_RECTD*, L_POINTD*);

	// Token: 0x060001DC RID: 476 RVA: 0x00027500 File Offset: 0x00026900
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_TopRight(L_RECTD*, L_POINTD*);

	// Token: 0x060001DD RID: 477 RVA: 0x00027540 File Offset: 0x00026940
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_BottomRight(L_RECTD*, L_POINTD*);

	// Token: 0x060001DE RID: 478 RVA: 0x00027580 File Offset: 0x00026980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_BottomLeft(L_RECTD*, L_POINTD*);

	// Token: 0x060001DF RID: 479 RVA: 0x000275C0 File Offset: 0x000269C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Location(L_RECTD*, L_POINTD*);

	// Token: 0x060001E0 RID: 480 RVA: 0x00027600 File Offset: 0x00026A00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Size(L_RECTD*, L_SIZED*);

	// Token: 0x060001E1 RID: 481 RVA: 0x00027610 File Offset: 0x00026A10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectD_ContainsPoint(L_RECTD*, L_POINTD*);

	// Token: 0x060001E2 RID: 482 RVA: 0x00027670 File Offset: 0x00026A70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectD_ContainsRect(L_RECTD*, L_RECTD*);

	// Token: 0x060001E3 RID: 483 RVA: 0x00027720 File Offset: 0x00026B20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectD_IntersectsWith(L_RECTD*, L_RECTD*);

	// Token: 0x060001E4 RID: 484 RVA: 0x00027870 File Offset: 0x00026C70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Intersect(L_RECTD*, L_RECTD*, L_RECTD*);

	// Token: 0x060001E5 RID: 485 RVA: 0x00027B70 File Offset: 0x00026F70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Union(L_RECTD*, L_RECTD*, L_RECTD*);

	// Token: 0x060001E6 RID: 486 RVA: 0x00027E70 File Offset: 0x00027270
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Offset(L_RECTD*, L_SIZED*);

	// Token: 0x060001E7 RID: 487 RVA: 0x00027E90 File Offset: 0x00027290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Inflate(L_RECTD*, L_SIZED*);

	// Token: 0x060001E8 RID: 488 RVA: 0x00027EE0 File Offset: 0x000272E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Scale(L_RECTD*, double, double);

	// Token: 0x060001E9 RID: 489 RVA: 0x00027FB0 File Offset: 0x000273B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_Transform(L_RECTD*, L_MATRIX*);

	// Token: 0x060001EA RID: 490 RVA: 0x00027FC0 File Offset: 0x000273C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RectD_ToRect(L_RECTD*, tagRECT*);

	// Token: 0x060001EB RID: 491 RVA: 0x00028070 File Offset: 0x00027470
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_LengthD_Make(L_LENGTHD*, double);

	// Token: 0x060001EC RID: 492 RVA: 0x00028080 File Offset: 0x00027480
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LengthD_IsEqual(L_LENGTHD*, L_LENGTHD*);

	// Token: 0x060001ED RID: 493 RVA: 0x00029980 File Offset: 0x00028D80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CurveToBezier(_CURVE*, int*, tagPOINT*);

	// Token: 0x060001EE RID: 494 RVA: 0x00029A90 File Offset: 0x00028E90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ScreenCaptureBitmap(HDC__*, _BITMAPHANDLE*, uint, tagRECT*);

	// Token: 0x060001EF RID: 495 RVA: 0x0010BB50 File Offset: 0x0010AF50
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int BitBlt(HDC__*, int, int, int, int, HDC__*, int, int, uint);

	// Token: 0x060001F0 RID: 496 RVA: 0x0010BB4A File Offset: 0x0010AF4A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* SelectObject(HDC__*, void*);

	// Token: 0x060001F1 RID: 497 RVA: 0x00029F60 File Offset: 0x00029360
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyFromClipboard(HWND__*, _BITMAPHANDLE*, uint);

	// Token: 0x060001F2 RID: 498 RVA: 0x0002A340 File Offset: 0x00029740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_ClipboardReady();

	// Token: 0x060001F3 RID: 499 RVA: 0x0002A380 File Offset: 0x00029780
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyToClipboard(HWND__*, _BITMAPHANDLE*, uint);

	// Token: 0x060001F4 RID: 500 RVA: 0x0010B9A6 File Offset: 0x0010ADA6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* SetClipboardData(uint, void*);

	// Token: 0x060001F5 RID: 501 RVA: 0x0010B9A0 File Offset: 0x0010ADA0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int EmptyClipboard();

	// Token: 0x060001F6 RID: 502 RVA: 0x0010B99A File Offset: 0x0010AD9A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int IsClipboardFormatAvailable(uint);

	// Token: 0x060001F7 RID: 503 RVA: 0x0010BB7A File Offset: 0x0010AF7A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PlayMetaFile(HDC__*, HMETAFILE__*);

	// Token: 0x060001F8 RID: 504 RVA: 0x0010BB74 File Offset: 0x0010AF74
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetViewportExtEx(HDC__*, int, int, tagSIZE*);

	// Token: 0x060001F9 RID: 505 RVA: 0x0010BB6E File Offset: 0x0010AF6E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetWindowExtEx(HDC__*, int, int, tagSIZE*);

	// Token: 0x060001FA RID: 506 RVA: 0x0010BB68 File Offset: 0x0010AF68
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetMapMode(HDC__*, int);

	// Token: 0x060001FB RID: 507 RVA: 0x0010B814 File Offset: 0x0010AC14
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GlobalUnlock(void*);

	// Token: 0x060001FC RID: 508 RVA: 0x0010B80E File Offset: 0x0010AC0E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalLock(void*);

	// Token: 0x060001FD RID: 509 RVA: 0x0010BB62 File Offset: 0x0010AF62
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PlayEnhMetaFile(HDC__*, HENHMETAFILE__*, tagRECT*);

	// Token: 0x060001FE RID: 510 RVA: 0x0010B994 File Offset: 0x0010AD94
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetRect(tagRECT*, int, int, int, int);

	// Token: 0x060001FF RID: 511 RVA: 0x0010BB5C File Offset: 0x0010AF5C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetEnhMetaFileHeader(HENHMETAFILE__*, uint, tagENHMETAHEADER*);

	// Token: 0x06000200 RID: 512 RVA: 0x0010B98E File Offset: 0x0010AD8E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int CloseClipboard();

	// Token: 0x06000201 RID: 513 RVA: 0x0010B988 File Offset: 0x0010AD88
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetClipboardData(uint);

	// Token: 0x06000202 RID: 514 RVA: 0x0010B982 File Offset: 0x0010AD82
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int OpenClipboard(HWND__*);

	// Token: 0x06000203 RID: 515 RVA: 0x0010BB56 File Offset: 0x0010AF56
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetDeviceCaps(HDC__*, int);

	// Token: 0x06000204 RID: 516 RVA: 0x0010B808 File Offset: 0x0010AC08
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int MulDiv(int, int, int);

	// Token: 0x06000205 RID: 517 RVA: 0x0010BEE4 File Offset: 0x0010B2E4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int labs(int);

	// Token: 0x06000206 RID: 518 RVA: 0x0010B97C File Offset: 0x0010AD7C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint RegisterClipboardFormatW(char*);

	// Token: 0x06000207 RID: 519 RVA: 0x0002C520 File Offset: 0x0002B920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertColorSpace(byte*, byte*, int, int, int);

	// Token: 0x06000208 RID: 520 RVA: 0x0002C580 File Offset: 0x0002B980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern _HSVREF L_RGBtoHSV(uint);

	// Token: 0x06000209 RID: 521 RVA: 0x0002C5C0 File Offset: 0x0002B9C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_HSVtoRGB(_HSVREF);

	// Token: 0x0600020A RID: 522 RVA: 0x0002C5F0 File Offset: 0x0002B9F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_ConvertToDDB(HDC__*, _BITMAPHANDLE*);

	// Token: 0x0600020B RID: 523 RVA: 0x0002C8D0 File Offset: 0x0002BCD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_ChangeToDDB(HDC__*, _BITMAPHANDLE*);

	// Token: 0x0600020C RID: 524 RVA: 0x0002C900 File Offset: 0x0002BD00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromDDB(HDC__*, _BITMAPHANDLE*, uint, HBITMAP__*, HPALETTE__*);

	// Token: 0x0600020D RID: 525 RVA: 0x0002CB00 File Offset: 0x0002BF00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromDDB(HDC__*, _BITMAPHANDLE*, uint, HBITMAP__*, HPALETTE__*);

	// Token: 0x0600020E RID: 526 RVA: 0x0010BB9E File Offset: 0x0010AF9E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetDIBits(HDC__*, HBITMAP__*, uint, uint, void*, tagBITMAPINFO*, uint);

	// Token: 0x0600020F RID: 527 RVA: 0x0010BB98 File Offset: 0x0010AF98
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetObjectW(void*, int, void*);

	// Token: 0x06000210 RID: 528 RVA: 0x0010BB92 File Offset: 0x0010AF92
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint RealizePalette(HDC__*);

	// Token: 0x06000211 RID: 529 RVA: 0x0010BB8C File Offset: 0x0010AF8C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HPALETTE__* SelectPalette(HDC__*, HPALETTE__*, int);

	// Token: 0x06000212 RID: 530 RVA: 0x0010BB86 File Offset: 0x0010AF86
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* CreateCompatibleBitmap(HDC__*, int, int);

	// Token: 0x06000213 RID: 531 RVA: 0x0010BB80 File Offset: 0x0010AF80
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* CreateBitmap(int, int, uint, uint, void*);

	// Token: 0x06000214 RID: 532 RVA: 0x0002CBF0 File Offset: 0x0002BFF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern GdiplusStartupInput* {ctor}(GdiplusStartupInput*, method, int, int);

	// Token: 0x06000215 RID: 533 RVA: 0x0002CCA0 File Offset: 0x0002C0A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(Image*, uint);

	// Token: 0x06000216 RID: 534 RVA: 0x0002CE80 File Offset: 0x0002C280
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern Brush* Clone(Brush*);

	// Token: 0x06000217 RID: 535 RVA: 0x0002CF60 File Offset: 0x0002C360
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(Brush*, uint);

	// Token: 0x06000218 RID: 536 RVA: 0x0002D040 File Offset: 0x0002C440
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(SolidBrush*, uint);

	// Token: 0x06000219 RID: 537 RVA: 0x0002D440 File Offset: 0x0002C840
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern Image* Clone(Image*);

	// Token: 0x0600021A RID: 538 RVA: 0x0002D540 File Offset: 0x0002C940
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(Bitmap*, uint);

	// Token: 0x0600021B RID: 539 RVA: 0x0002E3B0 File Offset: 0x0002D7B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS*, _BITMAPHANDLE*, _PAINTCALLBACKDATA*);

	// Token: 0x0600021C RID: 540 RVA: 0x0002E4B0 File Offset: 0x0002D8B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA*);

	// Token: 0x0600021D RID: 541 RVA: 0x0002E580 File Offset: 0x0002D980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(Graphics*, uint);

	// Token: 0x0600021E RID: 542 RVA: 0x0002E5C0 File Offset: 0x0002D9C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(ImageAttributes*, uint);

	// Token: 0x0600021F RID: 543 RVA: 0x0010B546 File Offset: 0x0010A946
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void LeaveCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000220 RID: 544 RVA: 0x0010C0EE File Offset: 0x0010B4EE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdiplusStartup(ulong*, GdiplusStartupInput*, GdiplusStartupOutput*);

	// Token: 0x06000221 RID: 545 RVA: 0x0010B540 File Offset: 0x0010A940
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void EnterCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000222 RID: 546 RVA: 0x0010B558 File Offset: 0x0010A958
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void DeleteCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000223 RID: 547 RVA: 0x0010B81A File Offset: 0x0010AC1A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void InitializeCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000224 RID: 548 RVA: 0x0010C0E8 File Offset: 0x0010B4E8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCreateBitmapFromScan0(int, int, int, int, byte*, GpBitmap**);

	// Token: 0x06000225 RID: 549 RVA: 0x0010C0E2 File Offset: 0x0010B4E2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipSetImagePalette(GpImage*, ColorPalette*);

	// Token: 0x06000226 RID: 550 RVA: 0x0010C0DC File Offset: 0x0010B4DC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipGetImagePixelFormat(GpImage*, int*);

	// Token: 0x06000227 RID: 551 RVA: 0x0010C0D6 File Offset: 0x0010B4D6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCloneImage(GpImage*, GpImage**);

	// Token: 0x06000228 RID: 552 RVA: 0x0010C0D0 File Offset: 0x0010B4D0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipRestoreGraphics(GpGraphics*, uint);

	// Token: 0x06000229 RID: 553 RVA: 0x0010C0CA File Offset: 0x0010B4CA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipSaveGraphics(GpGraphics*, uint*);

	// Token: 0x0600022A RID: 554 RVA: 0x0010C0C4 File Offset: 0x0010B4C4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipResetClip(GpGraphics*);

	// Token: 0x0600022B RID: 555 RVA: 0x0010C0BE File Offset: 0x0010B4BE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipSetClipHrgn(GpGraphics*, HRGN__*, CombineMode);

	// Token: 0x0600022C RID: 556 RVA: 0x0010C0B8 File Offset: 0x0010B4B8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipSetClipRectI(GpGraphics*, int, int, int, int, CombineMode);

	// Token: 0x0600022D RID: 557 RVA: 0x0010C0B2 File Offset: 0x0010B4B2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipDrawImageRectRectI(GpGraphics*, GpImage*, int, int, int, int, int, int, int, int, Unit, GpImageAttributes*, method, void*);

	// Token: 0x0600022E RID: 558 RVA: 0x0010C0AC File Offset: 0x0010B4AC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipFillRectangleI(GpGraphics*, GpBrush*, int, int, int, int);

	// Token: 0x0600022F RID: 559 RVA: 0x0010C0A6 File Offset: 0x0010B4A6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipSetPageUnit(GpGraphics*, Unit);

	// Token: 0x06000230 RID: 560 RVA: 0x0010C0A0 File Offset: 0x0010B4A0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipGetWorldTransform(GpGraphics*, Matrix*);

	// Token: 0x06000231 RID: 561 RVA: 0x0010C09A File Offset: 0x0010B49A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipDeleteGraphics(GpGraphics*);

	// Token: 0x06000232 RID: 562 RVA: 0x0010C094 File Offset: 0x0010B494
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCreateFromHDC(HDC__*, GpGraphics**);

	// Token: 0x06000233 RID: 563 RVA: 0x0010C08E File Offset: 0x0010B48E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipClonePath(GpPath*, GpPath**);

	// Token: 0x06000234 RID: 564 RVA: 0x0010C088 File Offset: 0x0010B488
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCloneStringFormat(GpStringFormat*, GpStringFormat**);

	// Token: 0x06000235 RID: 565 RVA: 0x0010C082 File Offset: 0x0010B482
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipDisposeImage(GpImage*);

	// Token: 0x06000236 RID: 566 RVA: 0x0010C07C File Offset: 0x0010B47C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCreateSolidFill(uint, GpSolidFill**);

	// Token: 0x06000237 RID: 567 RVA: 0x0010C076 File Offset: 0x0010B476
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCloneBrush(GpBrush*, GpBrush**);

	// Token: 0x06000238 RID: 568 RVA: 0x0010C070 File Offset: 0x0010B470
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipDeleteBrush(GpBrush*);

	// Token: 0x06000239 RID: 569 RVA: 0x0010C06A File Offset: 0x0010B46A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipGetMatrixElements(Matrix*, float*);

	// Token: 0x0600023A RID: 570 RVA: 0x0010C064 File Offset: 0x0010B464
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipDeleteMatrix(Matrix*);

	// Token: 0x0600023B RID: 571 RVA: 0x0010C05E File Offset: 0x0010B45E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCreateMatrix(Matrix**);

	// Token: 0x0600023C RID: 572 RVA: 0x0010C058 File Offset: 0x0010B458
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipSetImageAttributesColorKeys(GpImageAttributes*, ColorAdjustType, int, uint, uint);

	// Token: 0x0600023D RID: 573 RVA: 0x0010C052 File Offset: 0x0010B452
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipDisposeImageAttributes(GpImageAttributes*);

	// Token: 0x0600023E RID: 574 RVA: 0x0010C04C File Offset: 0x0010B44C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern Status GdipCreateImageAttributes(GpImageAttributes**);

	// Token: 0x0600023F RID: 575 RVA: 0x00109BA8 File Offset: 0x00108FA8
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void __ehvec_dtor(void*, ulong, int, method);

	// Token: 0x06000240 RID: 576 RVA: 0x0010C046 File Offset: 0x0010B446
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GdipAlloc(ulong);

	// Token: 0x06000241 RID: 577 RVA: 0x0010C040 File Offset: 0x0010B440
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void GdipFree(void*);

	// Token: 0x06000242 RID: 578 RVA: 0x0002EDC0 File Offset: 0x0002E1C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_GetDitherFlags(HDC__*, _BITMAPHANDLE*, int*, int*);

	// Token: 0x06000243 RID: 579 RVA: 0x0002EDE0 File Offset: 0x0002E1E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_CreatePaintPalette(HDC__*, _BITMAPHANDLE*);

	// Token: 0x06000244 RID: 580 RVA: 0x0002F320 File Offset: 0x0002E720
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDeviceCaps(void*, int, void*);

	// Token: 0x06000245 RID: 581 RVA: 0x0002F330 File Offset: 0x0002E730
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetMapMode(void*, void*);

	// Token: 0x06000246 RID: 582 RVA: 0x0002F340 File Offset: 0x0002E740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetStretchBltMode(void*, int, void*);

	// Token: 0x06000247 RID: 583 RVA: 0x0002F350 File Offset: 0x0002E750
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntersectClipRect(void*, int, int, int, int, void*);

	// Token: 0x06000248 RID: 584 RVA: 0x0002F370 File Offset: 0x0002E770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveDC(void*, void*);

	// Token: 0x06000249 RID: 585 RVA: 0x0002F380 File Offset: 0x0002E780
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RestoreDC(void*, int, void*);

	// Token: 0x0600024A RID: 586 RVA: 0x0002F390 File Offset: 0x0002E790
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StretchDIBits(void*, int, int, int, int, int, int, int, int, void*, tagBITMAPINFO*, uint, uint, void*);

	// Token: 0x0600024B RID: 587 RVA: 0x0002F410 File Offset: 0x0002E810
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetViewportOrgEx(void*, int, int, tagPOINT*, void*);

	// Token: 0x0600024C RID: 588 RVA: 0x0002F420 File Offset: 0x0002E820
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetViewportOrgEx(void*, tagPOINT*, void*);

	// Token: 0x0600024D RID: 589 RVA: 0x0002F430 File Offset: 0x0002E830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ExtSelectClipRgn(void*, HRGN__*, int, void*);

	// Token: 0x0600024E RID: 590 RVA: 0x0002F440 File Offset: 0x0002E840
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_SelectPalette(void*, HPALETTE__*, int, void*);

	// Token: 0x0600024F RID: 591 RVA: 0x0002F450 File Offset: 0x0002E850
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RealizePalette(void*, void*);

	// Token: 0x06000250 RID: 592 RVA: 0x0002F460 File Offset: 0x0002E860
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetGraphicsMode(void*, void*);

	// Token: 0x06000251 RID: 593 RVA: 0x0002F470 File Offset: 0x0002E870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetWorldTransform(void*, tagXFORM*, void*);

	// Token: 0x06000252 RID: 594 RVA: 0x0002F480 File Offset: 0x0002E880
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FillRect(void*, tagRECT*, uint, void*);

	// Token: 0x06000253 RID: 595 RVA: 0x00050030 File Offset: 0x0004F430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDCOverlay(HDC__*, _BITMAPHANDLE*, int, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint);

	// Token: 0x06000254 RID: 596 RVA: 0x00050AA0 File Offset: 0x0004FEA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDCBuffer(HDC__*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint, byte*, int, int);

	// Token: 0x06000255 RID: 597 RVA: 0x00050BE0 File Offset: 0x0004FFE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDC(HDC__*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint);

	// Token: 0x06000256 RID: 598 RVA: 0x00050CB0 File Offset: 0x000500B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CheckPaintCallbackData(_PAINTCALLBACKDATA*, _PAINTCALLBACKDATA*, _BITMAPHANDLE*, tagRECT*);

	// Token: 0x06000257 RID: 599 RVA: 0x00050EB0 File Offset: 0x000502B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA*, _BITMAPHANDLE*, int, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint);

	// Token: 0x06000258 RID: 600 RVA: 0x00051330 File Offset: 0x00050730
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDCBufferCallback(_PAINTCALLBACKDATA*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint, byte*, int, int);

	// Token: 0x06000259 RID: 601 RVA: 0x000519B0 File Offset: 0x00050DB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDCCallback(_PAINTCALLBACKDATA*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint);

	// Token: 0x0600025A RID: 602 RVA: 0x0010B9B8 File Offset: 0x0010ADB8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int OffsetRect(tagRECT*, int, int);

	// Token: 0x0600025B RID: 603 RVA: 0x0010B9B2 File Offset: 0x0010ADB2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int IntersectRect(tagRECT*, tagRECT*, tagRECT*);

	// Token: 0x0600025C RID: 604 RVA: 0x0010B9AC File Offset: 0x0010ADAC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int FillRect(HDC__*, tagRECT*, HBRUSH__*);

	// Token: 0x0600025D RID: 605 RVA: 0x0010BBE0 File Offset: 0x0010AFE0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetWorldTransform(HDC__*, tagXFORM*);

	// Token: 0x0600025E RID: 606 RVA: 0x0010BBDA File Offset: 0x0010AFDA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetGraphicsMode(HDC__*);

	// Token: 0x0600025F RID: 607 RVA: 0x0010BBD4 File Offset: 0x0010AFD4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ExtSelectClipRgn(HDC__*, HRGN__*, int);

	// Token: 0x06000260 RID: 608 RVA: 0x0010BBCE File Offset: 0x0010AFCE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetViewportOrgEx(HDC__*, tagPOINT*);

	// Token: 0x06000261 RID: 609 RVA: 0x0010BBC8 File Offset: 0x0010AFC8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetViewportOrgEx(HDC__*, int, int, tagPOINT*);

	// Token: 0x06000262 RID: 610 RVA: 0x0010BBC2 File Offset: 0x0010AFC2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int StretchDIBits(HDC__*, int, int, int, int, int, int, int, int, void*, tagBITMAPINFO*, uint, uint);

	// Token: 0x06000263 RID: 611 RVA: 0x0010BBBC File Offset: 0x0010AFBC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int RestoreDC(HDC__*, int);

	// Token: 0x06000264 RID: 612 RVA: 0x0010BBB6 File Offset: 0x0010AFB6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SaveDC(HDC__*);

	// Token: 0x06000265 RID: 613 RVA: 0x0010BBB0 File Offset: 0x0010AFB0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int IntersectClipRect(HDC__*, int, int, int, int);

	// Token: 0x06000266 RID: 614 RVA: 0x0010BBAA File Offset: 0x0010AFAA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetStretchBltMode(HDC__*, int);

	// Token: 0x06000267 RID: 615 RVA: 0x0010BBA4 File Offset: 0x0010AFA4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetMapMode(HDC__*);

	// Token: 0x06000268 RID: 616 RVA: 0x00051AB0 File Offset: 0x00050EB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void ModuleEnterCriticalSection();

	// Token: 0x06000269 RID: 617 RVA: 0x00051AF0 File Offset: 0x00050EF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void ModuleLeaveCriticalSection();

	// Token: 0x0600026A RID: 618 RVA: 0x00051C60 File Offset: 0x00051060
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintDCCMYKArray(HDC__*, _BITMAPHANDLE**, uint, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint, void*);

	// Token: 0x0600026B RID: 619 RVA: 0x00109E2E File Offset: 0x0010922E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void free(void*);

	// Token: 0x0600026C RID: 620 RVA: 0x0010BEEA File Offset: 0x0010B2EA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* calloc(ulong, ulong);

	// Token: 0x0600026D RID: 621 RVA: 0x000525B0 File Offset: 0x000519B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DIBToLead(_BITMAPHANDLE*, uint, void*);

	// Token: 0x0600026E RID: 622 RVA: 0x000525C0 File Offset: 0x000519C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DIBPTRToLead(_BITMAPHANDLE*, uint, void*);

	// Token: 0x0600026F RID: 623 RVA: 0x000527A0 File Offset: 0x00051BA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindowLevel(_BITMAPHANDLE*, int, int, tagRGBQUAD*, uint, uint);

	// Token: 0x06000270 RID: 624 RVA: 0x00052C70 File Offset: 0x00052070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindowLevelExt(_BITMAPHANDLE*, int, int, tagL_RGBQUAD16*, uint, uint);

	// Token: 0x06000271 RID: 625 RVA: 0x00052FE0 File Offset: 0x000523E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CalculatePaintModeRectangle(uint, uint, tagRECT*, uint, uint, uint);

	// Token: 0x06000272 RID: 626 RVA: 0x00053340 File Offset: 0x00052740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_DoubleBufferBegin(void*, HDC__*, int, int);

	// Token: 0x06000273 RID: 627 RVA: 0x00053430 File Offset: 0x00052830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DoubleBufferEnd(void*, HDC__*);

	// Token: 0x06000274 RID: 628 RVA: 0x00053490 File Offset: 0x00052890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DoubleBufferCreateHandle(void**);

	// Token: 0x06000275 RID: 629 RVA: 0x00053520 File Offset: 0x00052920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DoubleBufferDestroyHandle(void*);

	// Token: 0x06000276 RID: 630 RVA: 0x00053590 File Offset: 0x00052990
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DoubleBufferEnable(void*, int);

	// Token: 0x06000277 RID: 631 RVA: 0x00055DC0 File Offset: 0x000551C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindowLevelFillLUT(tagRGBQUAD*, uint, uint, uint, int, int, uint, uint, int, int, int, uint);

	// Token: 0x06000278 RID: 632 RVA: 0x000562E0 File Offset: 0x000556E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindowLevelFillLUT2(tagRGBQUAD*, uint, uint, uint, int, int, uint, uint, int, int, int, uint);

	// Token: 0x06000279 RID: 633 RVA: 0x00056760 File Offset: 0x00055B60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindowLevelFillLUTExt(tagL_RGBQUAD16*, uint, tagL_RGBQUAD16, tagL_RGBQUAD16, int, int, uint, uint, int, int, int, uint);

	// Token: 0x0600027A RID: 634 RVA: 0x00056E20 File Offset: 0x00056220
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindowHasMagGlass(HWND__*);

	// Token: 0x0600027B RID: 635 RVA: 0x00056E70 File Offset: 0x00056270
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartMagGlass(HWND__*, _BITMAPHANDLE*, tagRECT*, _MAGGLASSOPTIONS*, method, void*);

	// Token: 0x0600027C RID: 636 RVA: 0x00057520 File Offset: 0x00056920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateMagGlassRect(HWND__*, tagRECT*);

	// Token: 0x0600027D RID: 637 RVA: 0x00057640 File Offset: 0x00056A40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateMagGlassPaintFlags(HWND__*, uint);

	// Token: 0x0600027E RID: 638 RVA: 0x000576C0 File Offset: 0x00056AC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopMagGlass(HWND__*);

	// Token: 0x0600027F RID: 639 RVA: 0x00057720 File Offset: 0x00056B20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateMagGlassShape(HWND__*, uint, HRGN__*);

	// Token: 0x06000280 RID: 640 RVA: 0x00057840 File Offset: 0x00056C40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateMagGlass(HWND__*, uint*, byte*, int, int, int);

	// Token: 0x06000281 RID: 641 RVA: 0x00057D80 File Offset: 0x00057180
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateMagGlassBitmap(HWND__*, _BITMAPHANDLE*, int);

	// Token: 0x06000282 RID: 642 RVA: 0x00058050 File Offset: 0x00057450
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetMagGlassPaintOptions(HWND__*, _MAGGLASSPAINTOPTIONS*);

	// Token: 0x06000283 RID: 643 RVA: 0x00058100 File Offset: 0x00057500
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ShowMagGlass(HWND__*, int);

	// Token: 0x06000284 RID: 644 RVA: 0x000581E0 File Offset: 0x000575E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetMagGlassPos(HWND__*, int, int);

	// Token: 0x06000285 RID: 645 RVA: 0x0005B1A0 File Offset: 0x0005A5A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetMagGlassOwnerDrawCallback(HWND__*, method, void*);

	// Token: 0x06000286 RID: 646 RVA: 0x0010BA42 File Offset: 0x0010AE42
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* RemovePropW(HWND__*, char*);

	// Token: 0x06000287 RID: 647 RVA: 0x0010BA3C File Offset: 0x0010AE3C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PostMessageW(HWND__*, uint, ulong, long);

	// Token: 0x06000288 RID: 648 RVA: 0x0010BC2E File Offset: 0x0010B02E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SelectClipRgn(HDC__*, HRGN__*);

	// Token: 0x06000289 RID: 649 RVA: 0x0010BC28 File Offset: 0x0010B028
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int FrameRgn(HDC__*, HRGN__*, HBRUSH__*, int, int);

	// Token: 0x0600028A RID: 650 RVA: 0x0010BC22 File Offset: 0x0010B022
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int Ellipse(HDC__*, int, int, int, int);

	// Token: 0x0600028B RID: 651 RVA: 0x0010BC1C File Offset: 0x0010B01C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int Rectangle(HDC__*, int, int, int, int);

	// Token: 0x0600028C RID: 652 RVA: 0x0010BA36 File Offset: 0x0010AE36
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DrawEdge(HDC__*, tagRECT*, uint, uint);

	// Token: 0x0600028D RID: 653 RVA: 0x0010BC16 File Offset: 0x0010B016
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int Polyline(HDC__*, tagPOINT*, int);

	// Token: 0x0600028E RID: 654 RVA: 0x0010BC10 File Offset: 0x0010B010
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetROP2(HDC__*, int);

	// Token: 0x0600028F RID: 655 RVA: 0x0010BC0A File Offset: 0x0010B00A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetROP2(HDC__*);

	// Token: 0x06000290 RID: 656 RVA: 0x0010BC04 File Offset: 0x0010B004
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int LineTo(HDC__*, int, int);

	// Token: 0x06000291 RID: 657 RVA: 0x0010BBFE File Offset: 0x0010AFFE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int MoveToEx(HDC__*, int, int, tagPOINT*);

	// Token: 0x06000292 RID: 658 RVA: 0x0010BBF8 File Offset: 0x0010AFF8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetStockObject(int);

	// Token: 0x06000293 RID: 659 RVA: 0x0010BA30 File Offset: 0x0010AE30
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int UpdateWindow(HWND__*);

	// Token: 0x06000294 RID: 660 RVA: 0x0010BA2A File Offset: 0x0010AE2A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int InvalidateRgn(HWND__*, HRGN__*, int);

	// Token: 0x06000295 RID: 661 RVA: 0x0010BBF2 File Offset: 0x0010AFF2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int OffsetRgn(HRGN__*, int, int);

	// Token: 0x06000296 RID: 662 RVA: 0x0010BA24 File Offset: 0x0010AE24
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int EqualRect(tagRECT*, tagRECT*);

	// Token: 0x06000297 RID: 663 RVA: 0x0010BA1E File Offset: 0x0010AE1E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long CallWindowProcW(method, HWND__*, uint, ulong, long);

	// Token: 0x06000298 RID: 664 RVA: 0x0010BA18 File Offset: 0x0010AE18
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int InvalidateRect(HWND__*, tagRECT*, int);

	// Token: 0x06000299 RID: 665 RVA: 0x0010BA12 File Offset: 0x0010AE12
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HICON__* GetCursor();

	// Token: 0x0600029A RID: 666 RVA: 0x0010BA0C File Offset: 0x0010AE0C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int ReleaseCapture();

	// Token: 0x0600029B RID: 667 RVA: 0x0010BA06 File Offset: 0x0010AE06
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* GetCapture();

	// Token: 0x0600029C RID: 668 RVA: 0x0010BA00 File Offset: 0x0010AE00
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* SetCapture(HWND__*);

	// Token: 0x0600029D RID: 669 RVA: 0x0010B9FA File Offset: 0x0010ADFA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HICON__* SetCursor(HICON__*);

	// Token: 0x0600029E RID: 670 RVA: 0x0010B9F4 File Offset: 0x0010ADF4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long DefWindowProcW(HWND__*, uint, ulong, long);

	// Token: 0x0600029F RID: 671 RVA: 0x0010B9EE File Offset: 0x0010ADEE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int ShowCursor(int);

	// Token: 0x060002A0 RID: 672 RVA: 0x0010BBEC File Offset: 0x0010AFEC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetRgnBox(HRGN__*, tagRECT*);

	// Token: 0x060002A1 RID: 673 RVA: 0x0010BBE6 File Offset: 0x0010AFE6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int CombineRgn(HRGN__*, HRGN__*, HRGN__*, int);

	// Token: 0x060002A2 RID: 674 RVA: 0x0010B9E8 File Offset: 0x0010ADE8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* SetFocus(HWND__*);

	// Token: 0x060002A3 RID: 675 RVA: 0x0010B9E2 File Offset: 0x0010ADE2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HICON__* LoadCursorW(HINSTANCE__*, char*);

	// Token: 0x060002A4 RID: 676 RVA: 0x0010B9DC File Offset: 0x0010ADDC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long GetWindowLongPtrW(HWND__*, int);

	// Token: 0x060002A5 RID: 677 RVA: 0x0010B9D6 File Offset: 0x0010ADD6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long SetWindowLongPtrW(HWND__*, int, long);

	// Token: 0x060002A6 RID: 678 RVA: 0x0010B9D0 File Offset: 0x0010ADD0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int CopyRect(tagRECT*, tagRECT*);

	// Token: 0x060002A7 RID: 679 RVA: 0x0010B820 File Offset: 0x0010AC20
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HINSTANCE__* GetModuleHandleW(char*);

	// Token: 0x060002A8 RID: 680 RVA: 0x0010B9CA File Offset: 0x0010ADCA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetPropW(HWND__*, char*, void*);

	// Token: 0x060002A9 RID: 681 RVA: 0x0010B9C4 File Offset: 0x0010ADC4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetPropW(HWND__*, char*);

	// Token: 0x060002AA RID: 682 RVA: 0x0010B9BE File Offset: 0x0010ADBE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int IsWindow(HWND__*);

	// Token: 0x060002AB RID: 683 RVA: 0x0005C380 File Offset: 0x0005B780
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE*, int, int, uint, uint, uint, uint, int);

	// Token: 0x060002AC RID: 684 RVA: 0x0005CEB0 File Offset: 0x0005C2B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnMagicWand(_BITMAPHANDLE*, int, int, uint, uint, uint);

	// Token: 0x060002AD RID: 685 RVA: 0x0005CF00 File Offset: 0x0005C300
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_CopyMetafile(HMETAFILE__*, int);

	// Token: 0x060002AE RID: 686 RVA: 0x0005CF20 File Offset: 0x0005C320
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_DeleteMetaBitmap(_METABITMAP*);

	// Token: 0x060002AF RID: 687 RVA: 0x0005CF60 File Offset: 0x0005C360
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintMetaBitmap(HDC__*, _METABITMAP*, tagRECT*);

	// Token: 0x060002B0 RID: 688 RVA: 0x0005D030 File Offset: 0x0005C430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyMetaBitmap(_METABITMAP*, _METABITMAP*);

	// Token: 0x060002B1 RID: 689 RVA: 0x0005D0B0 File Offset: 0x0005C4B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AllocateMetaBitmapBits(_METABITMAP*, void**, uint*);

	// Token: 0x060002B2 RID: 690 RVA: 0x0005D210 File Offset: 0x0005C610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ParseMetaBits(byte*, uint, _METABITMAP*, int);

	// Token: 0x060002B3 RID: 691 RVA: 0x0005D6E0 File Offset: 0x0005CAE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetMetafileInfo(HMETAFILE__*, _METABITMAP*);

	// Token: 0x060002B4 RID: 692 RVA: 0x0005D8D0 File Offset: 0x0005CCD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadMetaBitmap(char*, _METABITMAP*);

	// Token: 0x060002B5 RID: 693 RVA: 0x0005DA00 File Offset: 0x0005CE00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE*, int);

	// Token: 0x060002B6 RID: 694 RVA: 0x0005DC70 File Offset: 0x0005D070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE*, int);

	// Token: 0x060002B7 RID: 695 RVA: 0x0005DE80 File Offset: 0x0005D280
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromMetafile(_BITMAPHANDLE*, uint, HMETAFILE__*, uint, uint);

	// Token: 0x060002B8 RID: 696 RVA: 0x0005DED0 File Offset: 0x0005D2D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromMetafile(_BITMAPHANDLE*, uint, HMETAFILE__*, uint, uint);

	// Token: 0x060002B9 RID: 697 RVA: 0x0005DF20 File Offset: 0x0005D320
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromWMF(_BITMAPHANDLE*, uint, HMETAFILE__*, uint, uint);

	// Token: 0x060002BA RID: 698 RVA: 0x0005DF70 File Offset: 0x0005D370
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromWMF2(_BITMAPHANDLE*, uint, HMETAFILE__*, uint, uint, uint);

	// Token: 0x060002BB RID: 699 RVA: 0x0005DFC0 File Offset: 0x0005D3C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromWMF(_BITMAPHANDLE*, uint, HMETAFILE__*, uint, uint);

	// Token: 0x060002BC RID: 700 RVA: 0x0005E010 File Offset: 0x0005D410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromWMF2(_BITMAPHANDLE*, uint, HMETAFILE__*, uint, uint, uint);

	// Token: 0x060002BD RID: 701 RVA: 0x0005E060 File Offset: 0x0005D460
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE*);

	// Token: 0x060002BE RID: 702 RVA: 0x0005E080 File Offset: 0x0005D480
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE*);

	// Token: 0x060002BF RID: 703 RVA: 0x0005E0D0 File Offset: 0x0005D4D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromEMF(_BITMAPHANDLE*, uint, HENHMETAFILE__*, uint, uint);

	// Token: 0x060002C0 RID: 704 RVA: 0x0005E120 File Offset: 0x0005D520
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromEMF2(_BITMAPHANDLE*, uint, HENHMETAFILE__*, uint, uint, uint);

	// Token: 0x060002C1 RID: 705 RVA: 0x0005E170 File Offset: 0x0005D570
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromEMF(_BITMAPHANDLE*, uint, HENHMETAFILE__*, uint, uint);

	// Token: 0x060002C2 RID: 706 RVA: 0x0005E1C0 File Offset: 0x0005D5C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromEMF2(_BITMAPHANDLE*, uint, HENHMETAFILE__*, uint, uint, uint);

	// Token: 0x060002C3 RID: 707 RVA: 0x0005E210 File Offset: 0x0005D610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE*);

	// Token: 0x060002C4 RID: 708 RVA: 0x0005E240 File Offset: 0x0005D640
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE*);

	// Token: 0x060002C5 RID: 709 RVA: 0x0010BC40 File Offset: 0x0010B040
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HMETAFILE__* CloseMetaFile(HDC__*);

	// Token: 0x060002C6 RID: 710 RVA: 0x0010BC3A File Offset: 0x0010B03A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* CloseEnhMetaFile(HDC__*);

	// Token: 0x060002C7 RID: 711 RVA: 0x0010BC34 File Offset: 0x0010B034
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetWindowOrgEx(HDC__*, int, int, tagPOINT*);

	// Token: 0x060002C8 RID: 712 RVA: 0x0005E900 File Offset: 0x0005DD00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPaintIntensity(_BITMAPHANDLE*, int);

	// Token: 0x060002C9 RID: 713 RVA: 0x0005E970 File Offset: 0x0005DD70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPaintContrast(_BITMAPHANDLE*, int);

	// Token: 0x060002CA RID: 714 RVA: 0x0005E9E0 File Offset: 0x0005DDE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPaintGamma(_BITMAPHANDLE*, uint);

	// Token: 0x060002CB RID: 715 RVA: 0x0005EA50 File Offset: 0x0005DE50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPaintIntensity(_BITMAPHANDLE*);

	// Token: 0x060002CC RID: 716 RVA: 0x0005EA80 File Offset: 0x0005DE80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPaintContrast(_BITMAPHANDLE*);

	// Token: 0x060002CD RID: 717 RVA: 0x0005EAB0 File Offset: 0x0005DEB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetPaintGamma(_BITMAPHANDLE*);

	// Token: 0x060002CE RID: 718 RVA: 0x0005EB20 File Offset: 0x0005DF20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreatePlayback(HPLAYBACK__**, _BITMAPHANDLE*, HBITMAPLIST__*);

	// Token: 0x060002CF RID: 719 RVA: 0x0005EC40 File Offset: 0x0005E040
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CancelPlaybackWait(HPLAYBACK__*);

	// Token: 0x060002D0 RID: 720 RVA: 0x0005ECA0 File Offset: 0x0005E0A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPlaybackState(HPLAYBACK__*, uint*);

	// Token: 0x060002D1 RID: 721 RVA: 0x0005F170 File Offset: 0x0005E570
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPlaybackUpdateRect(HPLAYBACK__*, tagRECT*, int);

	// Token: 0x060002D2 RID: 722 RVA: 0x0005F1F0 File Offset: 0x0005E5F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ClearPlaybackUpdateRect(HPLAYBACK__*);

	// Token: 0x060002D3 RID: 723 RVA: 0x0005F250 File Offset: 0x0005E650
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPlaybackDelay(HPLAYBACK__*, uint*);

	// Token: 0x060002D4 RID: 724 RVA: 0x0005F2F0 File Offset: 0x0005E6F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ProcessPlayback(HPLAYBACK__*, uint*);

	// Token: 0x060002D5 RID: 725 RVA: 0x0005F610 File Offset: 0x0005EA10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPlaybackIndex(HPLAYBACK__*, int*);

	// Token: 0x060002D6 RID: 726 RVA: 0x0005F6C0 File Offset: 0x0005EAC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DestroyPlayback(HPLAYBACK__*, HBITMAPLIST__**);

	// Token: 0x060002D7 RID: 727 RVA: 0x0005F760 File Offset: 0x0005EB60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPlaybackIndex(HPLAYBACK__*, int);

	// Token: 0x060002D8 RID: 728 RVA: 0x0005F820 File Offset: 0x0005EC20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AppendPlayback(HPLAYBACK__*, _BITMAPHANDLE*);

	// Token: 0x060002D9 RID: 729 RVA: 0x0005F960 File Offset: 0x0005ED60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ValidatePlaybackLines(HPLAYBACK__*, int, int);

	// Token: 0x060002DA RID: 730 RVA: 0x0010B51C File Offset: 0x0010A91C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetTickCount();

	// Token: 0x060002DB RID: 731 RVA: 0x0010BA48 File Offset: 0x0010AE48
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int UnionRect(tagRECT*, tagRECT*, tagRECT*);

	// Token: 0x060002DC RID: 732 RVA: 0x0010B826 File Offset: 0x0010AC26
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalHandle(void*);

	// Token: 0x060002DD RID: 733 RVA: 0x0005FB50 File Offset: 0x0005EF50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_PrintBitmap(HDC__*, _BITMAPHANDLE*, int, int, int, int, int);

	// Token: 0x060002DE RID: 734 RVA: 0x00060210 File Offset: 0x0005F610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_PrintBitmapFast(HDC__*, _BITMAPHANDLE*, int, int, int, int, int);

	// Token: 0x060002DF RID: 735 RVA: 0x0010BC5E File Offset: 0x0010B05E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int EndDoc(HDC__*);

	// Token: 0x060002E0 RID: 736 RVA: 0x0010BC58 File Offset: 0x0010B058
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int EndPage(HDC__*);

	// Token: 0x060002E1 RID: 737 RVA: 0x0010BC52 File Offset: 0x0010B052
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int AbortDoc(HDC__*);

	// Token: 0x060002E2 RID: 738 RVA: 0x0010BC4C File Offset: 0x0010B04C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int StartPage(HDC__*);

	// Token: 0x060002E3 RID: 739 RVA: 0x0010BC46 File Offset: 0x0010B046
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int StartDocW(HDC__*, _DOCINFOW*);

	// Token: 0x060002E4 RID: 740 RVA: 0x0010B82C File Offset: 0x0010AC2C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetProfileStringW(char*, char*, char*, char*, uint);

	// Token: 0x060002E5 RID: 741 RVA: 0x00060520 File Offset: 0x0005F920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE*, uint*);

	// Token: 0x060002E6 RID: 742 RVA: 0x00060580 File Offset: 0x0005F980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapClipSegments(_BITMAPHANDLE*, int, uint*, uint*);

	// Token: 0x060002E7 RID: 743 RVA: 0x00061860 File Offset: 0x00060C60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertHandleToRgn(HRGN__*, _LEADRGN**, int);

	// Token: 0x060002E8 RID: 744 RVA: 0x00061870 File Offset: 0x00060C70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CreateLeadRgnRect(_LEADRGN**, tagRECT*);

	// Token: 0x060002E9 RID: 745 RVA: 0x00061920 File Offset: 0x00060D20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int ClipLeadRgnRect(_LEADRGN*, tagRECT*);

	// Token: 0x060002EA RID: 746 RVA: 0x00061B00 File Offset: 0x00060F00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OffsetLeadRgn(_LEADRGN*, int, int);

	// Token: 0x060002EB RID: 747 RVA: 0x00061BE0 File Offset: 0x00060FE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FlipLeadRgn(_LEADRGN*, int);

	// Token: 0x060002EC RID: 748 RVA: 0x00061D50 File Offset: 0x00061150
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RotateLeadRgn(_LEADRGN*, int, int, int, int, int);

	// Token: 0x060002ED RID: 749 RVA: 0x00061EE0 File Offset: 0x000612E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int ScaleLeadRgn(_LEADRGN*, int, int, int, int);

	// Token: 0x060002EE RID: 750 RVA: 0x000625D0 File Offset: 0x000619D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int UpdateRegionViewPerspective(_LEADRGN*, int, int, int, int);

	// Token: 0x060002EF RID: 751 RVA: 0x00062AD0 File Offset: 0x00061ED0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_CopyLeadRgnPtr(void*, int*);

	// Token: 0x060002F0 RID: 752 RVA: 0x00062B00 File Offset: 0x00061F00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyLeadRgn(_LEADRGN**, _LEADRGN*);

	// Token: 0x060002F1 RID: 753 RVA: 0x00063440 File Offset: 0x00062840
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgn(_BITMAPHANDLE*, _RGNXFORM*, _LEADRGN*, uint);

	// Token: 0x060002F2 RID: 754 RVA: 0x00063820 File Offset: 0x00062C20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReverseBitmapRgn(_BITMAPHANDLE*);

	// Token: 0x060002F3 RID: 755 RVA: 0x00063950 File Offset: 0x00062D50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FlipBitmapRgn(_BITMAPHANDLE*);

	// Token: 0x060002F4 RID: 756 RVA: 0x00063990 File Offset: 0x00062D90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IsPtInRgn(_LEADRGN*, int, int);

	// Token: 0x060002F5 RID: 757 RVA: 0x00063A00 File Offset: 0x00062E00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IsPtInBitmapRgn(_BITMAPHANDLE*, int, int);

	// Token: 0x060002F6 RID: 758 RVA: 0x00063A50 File Offset: 0x00062E50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRgnArea(_BITMAPHANDLE*, ulong*);

	// Token: 0x060002F7 RID: 759 RVA: 0x00063CA0 File Offset: 0x000630A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetResizedRgnHandle(_BITMAPHANDLE*, tagRECT*, tagRECT*, HRGN__**, int*);

	// Token: 0x060002F8 RID: 760 RVA: 0x00063FE0 File Offset: 0x000633E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintRgnDCCallback(_PAINTCALLBACKDATA*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint);

	// Token: 0x060002F9 RID: 761 RVA: 0x00064390 File Offset: 0x00063790
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint, byte*, int, int);

	// Token: 0x060002FA RID: 762 RVA: 0x00064570 File Offset: 0x00063970
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintRgnDC(HDC__*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint);

	// Token: 0x060002FB RID: 763 RVA: 0x00064680 File Offset: 0x00063A80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PaintRgnDCBuffer(HDC__*, _BITMAPHANDLE*, tagRECT*, tagRECT*, tagRECT*, tagRECT*, uint, byte*, int, int);

	// Token: 0x060002FC RID: 764 RVA: 0x000650E0 File Offset: 0x000644E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FrameBitmapRgn2(HDC__*, HRGN__*, tagRECT*, uint);

	// Token: 0x060002FD RID: 765 RVA: 0x00065110 File Offset: 0x00064510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FrameBitmapRgn(HDC__*, _BITMAPHANDLE*, _RGNXFORM*, uint);

	// Token: 0x060002FE RID: 766 RVA: 0x00065220 File Offset: 0x00064620
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorBitmapRgn(HDC__*, _BITMAPHANDLE*, _RGNXFORM*, uint);

	// Token: 0x060002FF RID: 767 RVA: 0x000653C0 File Offset: 0x000647C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BitmapHasRgn(_BITMAPHANDLE*);

	// Token: 0x06000300 RID: 768 RVA: 0x000653F0 File Offset: 0x000647F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeBitmapRgn(_BITMAPHANDLE*);

	// Token: 0x06000301 RID: 769 RVA: 0x00065440 File Offset: 0x00064840
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRgnBounds(_BITMAPHANDLE*, _RGNXFORM*, tagRECT*);

	// Token: 0x06000302 RID: 770 RVA: 0x000654C0 File Offset: 0x000648C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE*, _RGNXFORM*, tagRECT*);

	// Token: 0x06000303 RID: 771 RVA: 0x00065550 File Offset: 0x00064950
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnRect(_BITMAPHANDLE*, _RGNXFORM*, tagRECT*, uint);

	// Token: 0x06000304 RID: 772 RVA: 0x000655E0 File Offset: 0x000649E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnRoundRect(_BITMAPHANDLE*, _RGNXFORM*, tagRECT*, int, int, uint);

	// Token: 0x06000305 RID: 773 RVA: 0x000657E0 File Offset: 0x00064BE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnCurve(_BITMAPHANDLE*, _RGNXFORM*, _CURVE*, uint);

	// Token: 0x06000306 RID: 774 RVA: 0x00065930 File Offset: 0x00064D30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnEllipse(_BITMAPHANDLE*, _RGNXFORM*, tagRECT*, uint);

	// Token: 0x06000307 RID: 775 RVA: 0x000659F0 File Offset: 0x00064DF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnPolygon(_BITMAPHANDLE*, _RGNXFORM*, tagPOINT*, uint, uint, uint);

	// Token: 0x06000308 RID: 776 RVA: 0x00065AB0 File Offset: 0x00064EB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntSetBitmapRgnRect(_BITMAPHANDLE*, _RGNXFORM*, tagRECT*, uint);

	// Token: 0x06000309 RID: 777 RVA: 0x00065B20 File Offset: 0x00064F20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OffsetBitmapRgn(_BITMAPHANDLE*, int, int);

	// Token: 0x0600030A RID: 778 RVA: 0x00065C30 File Offset: 0x00065030
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SizeBitmapRgn(_BITMAPHANDLE*, int, int);

	// Token: 0x0600030B RID: 779 RVA: 0x00065C70 File Offset: 0x00065070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnHandle(_BITMAPHANDLE*, _RGNXFORM*, HRGN__*, uint);

	// Token: 0x0600030C RID: 780 RVA: 0x00065D40 File Offset: 0x00065140
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapRgn(_BITMAPHANDLE*, _BITMAPHANDLE*, int, int);

	// Token: 0x0600030D RID: 781 RVA: 0x00065E30 File Offset: 0x00065230
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntRotateBitmapRgn(_BITMAPHANDLE*, int, int, int);

	// Token: 0x0600030E RID: 782 RVA: 0x00066820 File Offset: 0x00065C20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntGetBitmapRgnHandle(_BITMAPHANDLE*, _RGNXFORM*, HRGN__**, int*);

	// Token: 0x0600030F RID: 783 RVA: 0x00066A00 File Offset: 0x00065E00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRgnHandle(_BITMAPHANDLE*, _RGNXFORM*, HRGN__**);

	// Token: 0x06000310 RID: 784 RVA: 0x00066A90 File Offset: 0x00065E90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntShearBitmapRgn(_BITMAPHANDLE*, int);

	// Token: 0x06000311 RID: 785 RVA: 0x00066CA0 File Offset: 0x000660A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000312 RID: 786 RVA: 0x00066E20 File Offset: 0x00066220
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnFromMask(_BITMAPHANDLE*, _RGNXFORM*, _BITMAPHANDLE*, uint);

	// Token: 0x06000313 RID: 787 RVA: 0x00066FF0 File Offset: 0x000663F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnBorder(_BITMAPHANDLE*, int, int, uint, uint, uint, uint);

	// Token: 0x06000314 RID: 788 RVA: 0x00067040 File Offset: 0x00066440
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRgnData(_BITMAPHANDLE*, _RGNXFORM*, int, void*);

	// Token: 0x06000315 RID: 789 RVA: 0x00067110 File Offset: 0x00066510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnData(_BITMAPHANDLE*, _RGNXFORM*, int, void*, uint);

	// Token: 0x06000316 RID: 790 RVA: 0x00067230 File Offset: 0x00066630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnClip(_BITMAPHANDLE*, int);

	// Token: 0x06000317 RID: 791 RVA: 0x00067270 File Offset: 0x00066670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRgnClip(_BITMAPHANDLE*, int*);

	// Token: 0x06000318 RID: 792 RVA: 0x000672A0 File Offset: 0x000666A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CombineLeadRgn(_LEADRGN**, _LEADRGN*, _LEADRGN*, uint);

	// Token: 0x06000319 RID: 793 RVA: 0x00067370 File Offset: 0x00066770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SegmentsToRegion(_LEADRGN**, tagPOINT*, tagL_SEGMENTTYPE*, uint, uint);

	// Token: 0x0600031A RID: 794 RVA: 0x00067520 File Offset: 0x00066920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RegionToSegments(_LEADRGN*, tagPOINT**, tagL_SEGMENTTYPE**, uint*);

	// Token: 0x0600031B RID: 795 RVA: 0x000679E0 File Offset: 0x00066DE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_FreeRegionSegments(tagPOINT**, tagL_SEGMENTTYPE**);

	// Token: 0x0600031C RID: 796 RVA: 0x0010BC9A File Offset: 0x0010B09A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int EndPath(HDC__*);

	// Token: 0x0600031D RID: 797 RVA: 0x0010BC94 File Offset: 0x0010B094
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PolyBezier(HDC__*, tagPOINT*, uint);

	// Token: 0x0600031E RID: 798 RVA: 0x0010BC8E File Offset: 0x0010B08E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int BeginPath(HDC__*);

	// Token: 0x0600031F RID: 799 RVA: 0x0010BC88 File Offset: 0x0010B088
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetPolyFillMode(HDC__*, int);

	// Token: 0x06000320 RID: 800 RVA: 0x0010BC82 File Offset: 0x0010B082
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint SetBkColor(HDC__*, uint);

	// Token: 0x06000321 RID: 801 RVA: 0x0010BC7C File Offset: 0x0010B07C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PaintRgn(HDC__*, HRGN__*);

	// Token: 0x06000322 RID: 802 RVA: 0x0010BC76 File Offset: 0x0010B076
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PatBlt(HDC__*, int, int, int, int, uint);

	// Token: 0x06000323 RID: 803 RVA: 0x0010BC70 File Offset: 0x0010B070
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBRUSH__* CreatePatternBrush(HBITMAP__*);

	// Token: 0x06000324 RID: 804 RVA: 0x0010BC6A File Offset: 0x0010B06A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteObject(void*);

	// Token: 0x06000325 RID: 805 RVA: 0x0010BC64 File Offset: 0x0010B064
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetRegionData(HRGN__*, uint, _RGNDATA*);

	// Token: 0x06000326 RID: 806 RVA: 0x0010BEF0 File Offset: 0x0010B2F0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void qsort(void*, ulong, ulong, method);

	// Token: 0x06000327 RID: 807 RVA: 0x0010BA4E File Offset: 0x0010AE4E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int IsRectEmpty(tagRECT*);

	// Token: 0x06000328 RID: 808 RVA: 0x00069FA0 File Offset: 0x000693A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x06000329 RID: 809 RVA: 0x0006ACB0 File Offset: 0x0006A0B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE*, _HSVREF, _HSVREF, uint);

	// Token: 0x0600032A RID: 810 RVA: 0x0006ACF0 File Offset: 0x0006A0F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapRgnColor(_BITMAPHANDLE*, uint, uint);

	// Token: 0x0600032B RID: 811 RVA: 0x0006B010 File Offset: 0x0006A410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntSetBitmapRgnColor(_BITMAPHANDLE*, uint, uint);

	// Token: 0x0600032C RID: 812 RVA: 0x0006B870 File Offset: 0x0006AC70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_SetDisplayMode(uint, uint);

	// Token: 0x0600032D RID: 813 RVA: 0x0006B930 File Offset: 0x0006AD30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_GetDisplayMode();

	// Token: 0x0600032E RID: 814 RVA: 0x0006B970 File Offset: 0x0006AD70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UnderlayBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x0600032F RID: 815 RVA: 0x0006C3A0 File Offset: 0x0006B7A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_HasExpired();

	// Token: 0x06000330 RID: 816 RVA: 0x0006C3C0 File Offset: 0x0006B7C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_KernelHasExpired();

	// Token: 0x06000331 RID: 817 RVA: 0x0006C3E0 File Offset: 0x0006B7E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_InitBitmap(_BITMAPHANDLE*, uint, int, int, int);

	// Token: 0x06000332 RID: 818 RVA: 0x0006C400 File Offset: 0x0006B800
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_InitBitmapWithCallbacks(_BITMAPHANDLE*, uint, int, int, int, _BITMAPHANDLEDATACALLBACKS*);

	// Token: 0x06000333 RID: 819 RVA: 0x0006DE40 File Offset: 0x0006D240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapHeight(_BITMAPHANDLE*, int);

	// Token: 0x06000334 RID: 820 RVA: 0x0006E110 File Offset: 0x0006D510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SetAllocateBitmapCallback(method, void*, method*, void**);

	// Token: 0x06000335 RID: 821 RVA: 0x0006EA00 File Offset: 0x0006DE00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AllocateBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x06000336 RID: 822 RVA: 0x0006EBD0 File Offset: 0x0006DFD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AccessBitmap(_BITMAPHANDLE*);

	// Token: 0x06000337 RID: 823 RVA: 0x0006ECB0 File Offset: 0x0006E0B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReleaseBitmap(_BITMAPHANDLE*);

	// Token: 0x06000338 RID: 824 RVA: 0x0006EDA0 File Offset: 0x0006E1A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntAccessBitmap(_BITMAPHANDLE*, int*);

	// Token: 0x06000339 RID: 825 RVA: 0x0006EDD0 File Offset: 0x0006E1D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntReleaseBitmap(_BITMAPHANDLE*, int, int);

	// Token: 0x0600033A RID: 826 RVA: 0x0006EE00 File Offset: 0x0006E200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_FreeBitmap(_BITMAPHANDLE*);

	// Token: 0x0600033B RID: 827 RVA: 0x0006F130 File Offset: 0x0006E530
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, tagRGBQUAD*, uint, byte*, ulong);

	// Token: 0x0600033C RID: 828 RVA: 0x0006F1A0 File Offset: 0x0006E5A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateBitmapWithCallbacks(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, tagRGBQUAD*, uint, byte*, ulong, _BITMAPHANDLEDATACALLBACKS*);

	// Token: 0x0600033D RID: 829 RVA: 0x0006F320 File Offset: 0x0006E720
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapDataPointer(_BITMAPHANDLE*, byte*, ulong);

	// Token: 0x0600033E RID: 830 RVA: 0x0006F380 File Offset: 0x0006E780
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetDefaultMemoryType(uint);

	// Token: 0x0600033F RID: 831 RVA: 0x0006F410 File Offset: 0x0006E810
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDefaultMemoryType(uint*);

	// Token: 0x06000340 RID: 832 RVA: 0x0006F4A0 File Offset: 0x0006E8A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetMemoryThresholds(int, long, long, int, int, uint);

	// Token: 0x06000341 RID: 833 RVA: 0x0006F570 File Offset: 0x0006E970
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_GetMemoryThresholds(int*, long*, long*, int*, int*);

	// Token: 0x06000342 RID: 834 RVA: 0x0006F630 File Offset: 0x0006EA30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapMemoryInfo(_BITMAPHANDLE*, uint*, long*, uint*, uint*, uint*, uint*);

	// Token: 0x06000343 RID: 835 RVA: 0x0006FB60 File Offset: 0x0006EF60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapMemoryInfo(_BITMAPHANDLE*, uint, long, uint, uint, uint, uint, uint);

	// Token: 0x06000344 RID: 836 RVA: 0x0006FF10 File Offset: 0x0006F310
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetTempDirectory(char*);

	// Token: 0x06000345 RID: 837 RVA: 0x0006FFD0 File Offset: 0x0006F3D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetTempDirectory(char*, ulong);

	// Token: 0x06000346 RID: 838 RVA: 0x00070090 File Offset: 0x0006F490
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapDataCallbacks(_BITMAPHANDLE*, _BITMAPHANDLEDATACALLBACKS*);

	// Token: 0x06000347 RID: 839 RVA: 0x000701D0 File Offset: 0x0006F5D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapDataCallbacks(_BITMAPHANDLE*, _BITMAPHANDLEDATACALLBACKS**);

	// Token: 0x06000348 RID: 840 RVA: 0x0010BF02 File Offset: 0x0010B302
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscpy_s(char*, ulong, char*);

	// Token: 0x06000349 RID: 841 RVA: 0x0010B83E File Offset: 0x0010AC3E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetFileAttributesW(char*);

	// Token: 0x0600034A RID: 842 RVA: 0x0010B838 File Offset: 0x0010AC38
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* MapViewOfFile(void*, uint, uint, uint, ulong);

	// Token: 0x0600034B RID: 843 RVA: 0x0010B832 File Offset: 0x0010AC32
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int UnmapViewOfFile(void*);

	// Token: 0x0600034C RID: 844 RVA: 0x000EEF30 File Offset: 0x000EE330
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_LicLibAreAllServerLicActivated();

	// Token: 0x0600034D RID: 845 RVA: 0x0010BEFC File Offset: 0x0010B2FC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long _time64(long*);

	// Token: 0x0600034E RID: 846 RVA: 0x0010BEF6 File Offset: 0x0010B2F6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _localtime64_s(tm*, long*);

	// Token: 0x0600034F RID: 847 RVA: 0x00070270 File Offset: 0x0006F670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapAlpha(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000350 RID: 848 RVA: 0x000706C0 File Offset: 0x0006FAC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapAlpha(_BITMAPHANDLE*, _BITMAPHANDLE*);

	// Token: 0x06000351 RID: 849 RVA: 0x00071D00 File Offset: 0x00071100
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntInitLEADTOOLSData(int*, int*, int*, int);

	// Token: 0x06000352 RID: 850 RVA: 0x0010BF0E File Offset: 0x0010B30E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int sprintf_s(sbyte*, ulong, sbyte*, __arglist);

	// Token: 0x06000353 RID: 851 RVA: 0x000EEE40 File Offset: 0x000EE240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibGetExpireDate(ushort*, ushort*, ushort*);

	// Token: 0x06000354 RID: 852 RVA: 0x0010BABA File Offset: 0x0010AEBA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int EndDialog(HWND__*, long);

	// Token: 0x06000355 RID: 853 RVA: 0x0010BCAC File Offset: 0x0010B0AC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetBkMode(HDC__*, int);

	// Token: 0x06000356 RID: 854 RVA: 0x0010BAB4 File Offset: 0x0010AEB4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetSysColor(int);

	// Token: 0x06000357 RID: 855 RVA: 0x0010BCA6 File Offset: 0x0010B0A6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint SetTextColor(HDC__*, uint);

	// Token: 0x06000358 RID: 856 RVA: 0x0010BE62 File Offset: 0x0010B262
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HINSTANCE__* ShellExecuteW(HWND__*, char*, char*, char*, char*, int);

	// Token: 0x06000359 RID: 857 RVA: 0x0010BAAE File Offset: 0x0010AEAE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetDlgItemTextW(HWND__*, int, char*, int);

	// Token: 0x0600035A RID: 858 RVA: 0x0010BAA8 File Offset: 0x0010AEA8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* ChildWindowFromPoint(HWND__*, tagPOINT);

	// Token: 0x0600035B RID: 859 RVA: 0x0010BAA2 File Offset: 0x0010AEA2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ScreenToClient(HWND__*, tagPOINT*);

	// Token: 0x0600035C RID: 860 RVA: 0x0010BA9C File Offset: 0x0010AE9C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetCursorPos(tagPOINT*);

	// Token: 0x0600035D RID: 861 RVA: 0x0010BCA0 File Offset: 0x0010B0A0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HFONT__* CreateFontIndirectW(tagLOGFONTW*);

	// Token: 0x0600035E RID: 862 RVA: 0x0010BA96 File Offset: 0x0010AE96
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* GetDlgItem(HWND__*, int);

	// Token: 0x0600035F RID: 863 RVA: 0x0010BA90 File Offset: 0x0010AE90
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetDlgItemTextW(HWND__*, int, char*);

	// Token: 0x06000360 RID: 864 RVA: 0x0010BA8A File Offset: 0x0010AE8A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int EnumWindows(method, long);

	// Token: 0x06000361 RID: 865 RVA: 0x0010BA84 File Offset: 0x0010AE84
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long DialogBoxParamW(HINSTANCE__*, char*, HWND__*, method, long);

	// Token: 0x06000362 RID: 866 RVA: 0x0010B86E File Offset: 0x0010AC6E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* lstrcpyW(char*, char*);

	// Token: 0x06000363 RID: 867 RVA: 0x0010BF08 File Offset: 0x0010B308
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* wcsstr(char*, char*);

	// Token: 0x06000364 RID: 868 RVA: 0x0010B868 File Offset: 0x0010AC68
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalAlloc(uint, ulong);

	// Token: 0x06000365 RID: 869 RVA: 0x0010B862 File Offset: 0x0010AC62
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int lstrlenW(char*);

	// Token: 0x06000366 RID: 870 RVA: 0x0010BA7E File Offset: 0x0010AE7E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wsprintfW(char*, char*, __arglist);

	// Token: 0x06000367 RID: 871 RVA: 0x0010B85C File Offset: 0x0010AC5C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateThread(_SECURITY_ATTRIBUTES*, ulong, method, void*, uint, uint*);

	// Token: 0x06000368 RID: 872 RVA: 0x0010B856 File Offset: 0x0010AC56
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateEventW(_SECURITY_ATTRIBUTES*, int, int, char*);

	// Token: 0x06000369 RID: 873 RVA: 0x0010B522 File Offset: 0x0010A922
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetCurrentThreadId();

	// Token: 0x0600036A RID: 874 RVA: 0x0010BA78 File Offset: 0x0010AE78
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetWindowTextW(HWND__*, char*);

	// Token: 0x0600036B RID: 875 RVA: 0x0010B850 File Offset: 0x0010AC50
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalFree(void*);

	// Token: 0x0600036C RID: 876 RVA: 0x0010BA72 File Offset: 0x0010AE72
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* CreateDialogIndirectParamW(HINSTANCE__*, DLGTEMPLATE*, HWND__*, method, long);

	// Token: 0x0600036D RID: 877 RVA: 0x0010B84A File Offset: 0x0010AC4A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int CloseHandle(void*);

	// Token: 0x0600036E RID: 878 RVA: 0x0010B55E File Offset: 0x0010A95E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint WaitForSingleObject(void*, uint);

	// Token: 0x0600036F RID: 879 RVA: 0x0010B844 File Offset: 0x0010AC44
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetEvent(void*);

	// Token: 0x06000370 RID: 880 RVA: 0x0010BA6C File Offset: 0x0010AE6C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DestroyWindow(HWND__*);

	// Token: 0x06000371 RID: 881 RVA: 0x0010BA66 File Offset: 0x0010AE66
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int KillTimer(HWND__*, ulong);

	// Token: 0x06000372 RID: 882 RVA: 0x0010BA60 File Offset: 0x0010AE60
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long SendMessageW(HWND__*, uint, ulong, long);

	// Token: 0x06000373 RID: 883 RVA: 0x0010BA5A File Offset: 0x0010AE5A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HICON__* LoadIconW(HINSTANCE__*, char*);

	// Token: 0x06000374 RID: 884 RVA: 0x0010BA54 File Offset: 0x0010AE54
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ShowWindow(HWND__*, int);

	// Token: 0x06000375 RID: 885 RVA: 0x000720E0 File Offset: 0x000714E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapColorCountExt(_BITMAPHANDLE*, uint*, tagRGBQUAD*);

	// Token: 0x06000376 RID: 886 RVA: 0x000741B0 File Offset: 0x000735B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint* L_CreateUserMatchTable(tagRGBQUAD*, uint);

	// Token: 0x06000377 RID: 887 RVA: 0x000742A0 File Offset: 0x000736A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeUserMatchTable(uint*);

	// Token: 0x06000378 RID: 888 RVA: 0x00075E40 File Offset: 0x00075240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorResBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, int, uint, tagRGBQUAD*, HPALETTE__*, uint, method, void*);

	// Token: 0x06000379 RID: 889 RVA: 0x000761C0 File Offset: 0x000755C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorResBitmapListExt(HBITMAPLIST__*, int, uint, tagRGBQUAD*, HPALETTE__*, uint, method, void*);

	// Token: 0x0600037A RID: 890 RVA: 0x00076550 File Offset: 0x00075950
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorResBitmapList(HBITMAPLIST__*, int, uint, tagRGBQUAD*, HPALETTE__*, uint);

	// Token: 0x0600037B RID: 891 RVA: 0x000765C0 File Offset: 0x000759C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(CColorMatch*, uint);

	// Token: 0x0600037C RID: 892 RVA: 0x0010BCB2 File Offset: 0x0010B0B2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetSystemPaletteEntries(HDC__*, uint, uint, tagPALETTEENTRY*);

	// Token: 0x0600037D RID: 893 RVA: 0x000794B0 File Offset: 0x000788B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CombineBitmapKrn(_BITMAPHANDLE*, int, int, int, int, _BITMAPHANDLE*, int, int, uint);

	// Token: 0x0600037E RID: 894 RVA: 0x000798A0 File Offset: 0x00078CA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapHandle(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x0600037F RID: 895 RVA: 0x00079910 File Offset: 0x00078D10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapData(_BITMAPHANDLE*, _BITMAPHANDLE*);

	// Token: 0x06000380 RID: 896 RVA: 0x00079EF0 File Offset: 0x000792F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000381 RID: 897 RVA: 0x0007A020 File Offset: 0x00079420
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmap2(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, uint);

	// Token: 0x06000382 RID: 898 RVA: 0x0007A850 File Offset: 0x00079C50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapRect(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, int, int, uint, uint);

	// Token: 0x06000383 RID: 899 RVA: 0x0007A970 File Offset: 0x00079D70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapRect2(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, int, int, uint, uint, uint);

	// Token: 0x06000384 RID: 900 RVA: 0x0007AB40 File Offset: 0x00079F40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_TrimBitmap(_BITMAPHANDLE*, int, int, uint, uint);

	// Token: 0x06000385 RID: 901 RVA: 0x0007C2B0 File Offset: 0x0007B6B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateGrayScaleBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, int);

	// Token: 0x06000386 RID: 902 RVA: 0x0007C370 File Offset: 0x0007B770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_CalcConvertSize(int, int, int, int);

	// Token: 0x06000387 RID: 903 RVA: 0x00094160 File Offset: 0x00093560
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertBufferExt(byte*, int, int, int, int, int, tagRGBQUAD*, tagRGBQUAD*, uint, int, int);

	// Token: 0x06000388 RID: 904 RVA: 0x000941F0 File Offset: 0x000935F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertBufferExt2(byte*, int, int, int, int, int, tagRGBQUAD*, tagRGBQUAD*, tagL_RGBQUAD16*, tagL_RGBQUAD16*, uint, int, int);

	// Token: 0x06000389 RID: 905 RVA: 0x00094290 File Offset: 0x00093690
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertBufferExt3(byte*, int, int, int, int, int, tagRGBQUAD*, tagRGBQUAD*, tagL_RGBQUAD16*, tagL_RGBQUAD16*, uint, int, int, uint);

	// Token: 0x0600038A RID: 906 RVA: 0x00094330 File Offset: 0x00093730
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertBuffer(byte*, int, int, int, int, int, tagRGBQUAD*, tagRGBQUAD*);

	// Token: 0x0600038B RID: 907 RVA: 0x00094780 File Offset: 0x00093B80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PadPixelData(byte*, int, int, int, int, int);

	// Token: 0x0600038C RID: 908 RVA: 0x000948A0 File Offset: 0x00093CA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetDefaultXResolution(int);

	// Token: 0x0600038D RID: 909 RVA: 0x00094910 File Offset: 0x00093D10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_GetDefaultXResolution();

	// Token: 0x0600038E RID: 910 RVA: 0x00094970 File Offset: 0x00093D70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetDefaultYResolution(int);

	// Token: 0x0600038F RID: 911 RVA: 0x000949E0 File Offset: 0x00093DE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_GetDefaultYResolution();

	// Token: 0x06000390 RID: 912 RVA: 0x00094A40 File Offset: 0x00093E40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_DefaultDithering(uint);

	// Token: 0x06000391 RID: 913 RVA: 0x00094AB0 File Offset: 0x00093EB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_GetDefaultDithering();

	// Token: 0x06000392 RID: 914 RVA: 0x00094B10 File Offset: 0x00093F10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint* L_SetUserMatchTable(uint*);

	// Token: 0x06000393 RID: 915 RVA: 0x00095E00 File Offset: 0x00095200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeFromDIB(_BITMAPHANDLE*, uint, void*);

	// Token: 0x06000394 RID: 916 RVA: 0x00095E30 File Offset: 0x00095230
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MirrorFromDIB(_BITMAPHANDLE*, uint, void*);

	// Token: 0x06000395 RID: 917 RVA: 0x000965A0 File Offset: 0x000959A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_ChangeToDIB(_BITMAPHANDLE*, uint);

	// Token: 0x06000396 RID: 918 RVA: 0x00096CD0 File Offset: 0x000960D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* ConvertToDIB(_BITMAPHANDLE*, uint, uint*);

	// Token: 0x06000397 RID: 919 RVA: 0x00096CE0 File Offset: 0x000960E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_ConvertToDIB(_BITMAPHANDLE*, uint);

	// Token: 0x06000398 RID: 920 RVA: 0x00097FA0 File Offset: 0x000973A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertFromDIB(_BITMAPHANDLE*, uint, tagBITMAPINFO*, byte*);

	// Token: 0x06000399 RID: 921 RVA: 0x00098E90 File Offset: 0x00098290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDisDispatch(void*);

	// Token: 0x0600039A RID: 922 RVA: 0x00098EE0 File Offset: 0x000982E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetDisDispatch(void*);

	// Token: 0x0600039B RID: 923 RVA: 0x00098F10 File Offset: 0x00098310
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_ResetDisDispatch();

	// Token: 0x0600039C RID: 924 RVA: 0x00099010 File Offset: 0x00098410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteLeadRgn(void*);

	// Token: 0x0600039D RID: 925 RVA: 0x00099200 File Offset: 0x00098600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern char* L_SkipPath(char*);

	// Token: 0x0600039E RID: 926 RVA: 0x00099260 File Offset: 0x00098660
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IsMissingFile(char*);

	// Token: 0x0600039F RID: 927 RVA: 0x0010BF14 File Offset: 0x0010B314
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* wcsrchr(char*, [MarshalAs(UnmanagedType.U2)] char);

	// Token: 0x060003A0 RID: 928 RVA: 0x000992B0 File Offset: 0x000986B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FillBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x060003A1 RID: 929 RVA: 0x000992C0 File Offset: 0x000986C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FillBitmap2(_BITMAPHANDLE*, uint, byte);

	// Token: 0x060003A2 RID: 930 RVA: 0x00099670 File Offset: 0x00098A70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ClearBitmap(_BITMAPHANDLE*);

	// Token: 0x060003A3 RID: 931 RVA: 0x00099A20 File Offset: 0x00098E20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapAlphaValues(_BITMAPHANDLE*, ushort);

	// Token: 0x060003A4 RID: 932 RVA: 0x0009A4F0 File Offset: 0x000998F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntFlipBitmap(_BITMAPHANDLE*);

	// Token: 0x060003A5 RID: 933 RVA: 0x0009A5D0 File Offset: 0x000999D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FlipBitmap(_BITMAPHANDLE*);

	// Token: 0x060003A6 RID: 934 RVA: 0x0009A620 File Offset: 0x00099A20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE*);

	// Token: 0x060003A7 RID: 935 RVA: 0x0009A6E0 File Offset: 0x00099AE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FlipBitmapViewPerspective(_BITMAPHANDLE*);

	// Token: 0x060003A8 RID: 936 RVA: 0x0009A7B0 File Offset: 0x00099BB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Gray32To16(int, uint*, ushort*, uint, int, long, long);

	// Token: 0x060003A9 RID: 937 RVA: 0x0009AAE0 File Offset: 0x00099EE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_Gray32To8(int, uint*, byte*, uint, int, long, long);

	// Token: 0x060003AA RID: 938 RVA: 0x0009C060 File Offset: 0x0009B460
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntGetMinMaxValGray(_BITMAPHANDLE*, long*, long*);

	// Token: 0x060003AB RID: 939 RVA: 0x0009C300 File Offset: 0x0009B700
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GrayScaleBitmap(_BITMAPHANDLE*, int);

	// Token: 0x060003AC RID: 940 RVA: 0x0009D6F0 File Offset: 0x0009CAF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagHugeMemoryHandle* L_AllocHugeMemory(uint);

	// Token: 0x060003AD RID: 941 RVA: 0x0009D870 File Offset: 0x0009CC70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_FreeHugeMemory(tagHugeMemoryHandle*);

	// Token: 0x060003AE RID: 942 RVA: 0x0009D8D0 File Offset: 0x0009CCD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AccessHugeMemory(tagHugeMemoryHandle*, void**, uint, uint);

	// Token: 0x060003AF RID: 943 RVA: 0x0009D9A0 File Offset: 0x0009CDA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ZeroHugeMemory(tagHugeMemoryHandle*, uint, uint);

	// Token: 0x060003B0 RID: 944 RVA: 0x0010B874 File Offset: 0x0010AC74
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void GetSystemInfo(_SYSTEM_INFO*);

	// Token: 0x060003B1 RID: 945 RVA: 0x0009DAB0 File Offset: 0x0009CEB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_CreateLeadDC(_BITMAPHANDLE*);

	// Token: 0x060003B2 RID: 946 RVA: 0x0009DE50 File Offset: 0x0009D250
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteLeadDC(HDC__*);

	// Token: 0x060003B3 RID: 947 RVA: 0x0010B7D2 File Offset: 0x0010ABD2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetCurrentProcess();

	// Token: 0x060003B4 RID: 948 RVA: 0x0009DF10 File Offset: 0x0009D310
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateBitmapList(HBITMAPLIST__**);

	// Token: 0x060003B5 RID: 949 RVA: 0x0009DF80 File Offset: 0x0009D380
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RemoveBitmapListItem(HBITMAPLIST__*, uint, _BITMAPHANDLE*);

	// Token: 0x060003B6 RID: 950 RVA: 0x0009E0D0 File Offset: 0x0009D4D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReplaceBitmapListItem(HBITMAPLIST__*, uint, _BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x060003B7 RID: 951 RVA: 0x0009E1D0 File Offset: 0x0009D5D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_InsertBitmapListItem(HBITMAPLIST__*, uint, _BITMAPHANDLE*);

	// Token: 0x060003B8 RID: 952 RVA: 0x0009E380 File Offset: 0x0009D780
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteBitmapListItems(HBITMAPLIST__*, uint, uint);

	// Token: 0x060003B9 RID: 953 RVA: 0x0009E400 File Offset: 0x0009D800
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DestroyBitmapList(HBITMAPLIST__*);

	// Token: 0x060003BA RID: 954 RVA: 0x0009E450 File Offset: 0x0009D850
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapListCount(HBITMAPLIST__*, uint*);

	// Token: 0x060003BB RID: 955 RVA: 0x0009E470 File Offset: 0x0009D870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapListItem(HBITMAPLIST__*, uint, _BITMAPHANDLE*, uint);

	// Token: 0x060003BC RID: 956 RVA: 0x0009E580 File Offset: 0x0009D980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapListItem(HBITMAPLIST__*, uint, _BITMAPHANDLE*);

	// Token: 0x060003BD RID: 957 RVA: 0x0009E640 File Offset: 0x0009DA40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapListItems(HBITMAPLIST__**, HBITMAPLIST__*, uint, uint);

	// Token: 0x060003BE RID: 958 RVA: 0x0009E760 File Offset: 0x0009DB60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MoveBitmapListItems(HBITMAPLIST__**, HBITMAPLIST__*, uint, uint);

	// Token: 0x060003BF RID: 959 RVA: 0x0009E980 File Offset: 0x0009DD80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern char* DecryptString(char*, char*);

	// Token: 0x060003C0 RID: 960 RVA: 0x0009ED20 File Offset: 0x0009E120
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_IsSupportLocked(uint);

	// Token: 0x060003C1 RID: 961 RVA: 0x0009EEF0 File Offset: 0x0009E2F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_IntCheckShutdown();

	// Token: 0x060003C2 RID: 962 RVA: 0x0009EF50 File Offset: 0x0009E350
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_IntShutdown2(uint);

	// Token: 0x060003C3 RID: 963 RVA: 0x0009F010 File Offset: 0x0009E410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_IntResetLicense();

	// Token: 0x060003C4 RID: 964 RVA: 0x0009F1E0 File Offset: 0x0009E5E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetLicenseBuffer(byte*, long, char*);

	// Token: 0x060003C5 RID: 965 RVA: 0x0009F560 File Offset: 0x0009E960
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_EnableLicenseLogging(int, char*);

	// Token: 0x060003C6 RID: 966 RVA: 0x0009F5D0 File Offset: 0x0009E9D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetLicenseFile(char*, char*);

	// Token: 0x060003C7 RID: 967 RVA: 0x0010BF62 File Offset: 0x0010B362
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int vswprintf_s(char*, ulong, char*, sbyte*);

	// Token: 0x060003C8 RID: 968 RVA: 0x0010BF5C File Offset: 0x0010B35C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscat_s(char*, ulong, char*);

	// Token: 0x060003C9 RID: 969 RVA: 0x0010BF56 File Offset: 0x0010B356
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wunlink(char*);

	// Token: 0x060003CA RID: 970 RVA: 0x0010BF50 File Offset: 0x0010B350
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wsystem(char*);

	// Token: 0x060003CB RID: 971 RVA: 0x0010BF4A File Offset: 0x0010B34A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int swprintf_s(char*, ulong, char*, __arglist);

	// Token: 0x060003CC RID: 972 RVA: 0x0010BF44 File Offset: 0x0010B344
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wcslwr_s(char*, ulong);

	// Token: 0x060003CD RID: 973 RVA: 0x0010BF3E File Offset: 0x0010B33E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int fclose(_iobuf*);

	// Token: 0x060003CE RID: 974 RVA: 0x0010BF38 File Offset: 0x0010B338
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int fwprintf(_iobuf*, char*, __arglist);

	// Token: 0x060003CF RID: 975 RVA: 0x0010BF32 File Offset: 0x0010B332
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wfopen_s(_iobuf**, char*, char*);

	// Token: 0x060003D0 RID: 976 RVA: 0x0010BF2C File Offset: 0x0010B32C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* _wtempnam(char*, char*);

	// Token: 0x060003D1 RID: 977 RVA: 0x0010B880 File Offset: 0x0010AC80
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetTempPathW(uint, char*);

	// Token: 0x060003D2 RID: 978 RVA: 0x0010BF26 File Offset: 0x0010B326
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _waccess_s(char*, int);

	// Token: 0x060003D3 RID: 979 RVA: 0x0010BF20 File Offset: 0x0010B320
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* _wgetcwd(char*, int);

	// Token: 0x060003D4 RID: 980 RVA: 0x0010BF1A File Offset: 0x0010B31A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int toupper(int);

	// Token: 0x060003D5 RID: 981 RVA: 0x000EEE00 File Offset: 0x000EE200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_LicLibEnableLogging(int);

	// Token: 0x060003D6 RID: 982 RVA: 0x000EEDC0 File Offset: 0x000EE1C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibSetLoggingPathName(char*);

	// Token: 0x060003D7 RID: 983 RVA: 0x000EF150 File Offset: 0x000EE550
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibSetLoggingResourceInstance(HINSTANCE__*);

	// Token: 0x060003D8 RID: 984 RVA: 0x000EEF50 File Offset: 0x000EE350
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibIsServerLicActivated(char*, char*);

	// Token: 0x060003D9 RID: 985 RVA: 0x000EED40 File Offset: 0x000EE140
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibIsSuperServerLicense(char*, char*);

	// Token: 0x060003DA RID: 986 RVA: 0x000EED60 File Offset: 0x000EE160
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibIsServerLicense(char*, char*);

	// Token: 0x060003DB RID: 987 RVA: 0x000EED00 File Offset: 0x000EE100
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_LicLibIsSupportPresent(uint, uint, uint);

	// Token: 0x060003DC RID: 988 RVA: 0x000EED80 File Offset: 0x000EE180
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibDetectVersion(uint*, uint*);

	// Token: 0x060003DD RID: 989 RVA: 0x000EEEF0 File Offset: 0x000EE2F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_LicLibIsAnyAnEvalLicense();

	// Token: 0x060003DE RID: 990 RVA: 0x000EEBC0 File Offset: 0x000EDFC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LicLibInstallLicense(char*, char*);

	// Token: 0x060003DF RID: 991 RVA: 0x000EECE0 File Offset: 0x000EE0E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_LicLibLicensesReset();

	// Token: 0x060003E0 RID: 992 RVA: 0x000EEDB0 File Offset: 0x000EE1B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_LicLibGetLastErrorCode();

	// Token: 0x060003E1 RID: 993 RVA: 0x0010B534 File Offset: 0x0010A934
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int MultiByteToWideChar(uint, uint, sbyte*, int, char*, int);

	// Token: 0x060003E2 RID: 994 RVA: 0x0010B87A File Offset: 0x0010AC7A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetModuleFileNameW(HINSTANCE__*, char*, uint);

	// Token: 0x060003E3 RID: 995 RVA: 0x0009FD30 File Offset: 0x0009F130
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntReverseBitmap(_BITMAPHANDLE*);

	// Token: 0x060003E4 RID: 996 RVA: 0x000A0110 File Offset: 0x0009F510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReverseBitmap(_BITMAPHANDLE*);

	// Token: 0x060003E5 RID: 997 RVA: 0x000A0160 File Offset: 0x0009F560
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE*);

	// Token: 0x060003E6 RID: 998 RVA: 0x000A0220 File Offset: 0x0009F620
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReverseBitmapViewPerspective(_BITMAPHANDLE*);

	// Token: 0x060003E7 RID: 999 RVA: 0x000A0FC0 File Offset: 0x000A03C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MirrorLine(byte*, uint, int);

	// Token: 0x060003E8 RID: 1000 RVA: 0x000A45B0 File Offset: 0x000A39B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateBitmapListOptPal(HBITMAPLIST__*, tagRGBQUAD*, uint*, uint**, int*);

	// Token: 0x060003E9 RID: 1001 RVA: 0x000A47D0 File Offset: 0x000A3BD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetBitmapPaletteEntries(_BITMAPHANDLE*, uint, uint, tagRGBQUAD*);

	// Token: 0x060003EA RID: 1002 RVA: 0x000A4840 File Offset: 0x000A3C40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD*, uint);

	// Token: 0x060003EB RID: 1003 RVA: 0x000A48D0 File Offset: 0x000A3CD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_CreatePalette(tagRGBQUAD*, uint);

	// Token: 0x060003EC RID: 1004 RVA: 0x000A4970 File Offset: 0x000A3D70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetPaletteSize(HPALETTE__*);

	// Token: 0x060003ED RID: 1005 RVA: 0x000A49A0 File Offset: 0x000A3DA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetPaletteEntries(HPALETTE__*, uint, uint, tagRGBQUAD*);

	// Token: 0x060003EE RID: 1006 RVA: 0x000A4A50 File Offset: 0x000A3E50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_SetPaletteEntries(HPALETTE__*, uint, uint, tagRGBQUAD*);

	// Token: 0x060003EF RID: 1007 RVA: 0x000A4B10 File Offset: 0x000A3F10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_CreateSystemPalette();

	// Token: 0x060003F0 RID: 1008 RVA: 0x000A4BA0 File Offset: 0x000A3FA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetNearestPaletteIndex(_BITMAPHANDLE*, uint);

	// Token: 0x060003F1 RID: 1009 RVA: 0x000A4C00 File Offset: 0x000A4000
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern L_HFILE__* L_OsCreat(char*, int);

	// Token: 0x060003F2 RID: 1010 RVA: 0x000A4C60 File Offset: 0x000A4060
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OsGetTempName(char*);

	// Token: 0x060003F3 RID: 1011 RVA: 0x000A4D40 File Offset: 0x000A4140
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern L_HFILE__* L_OsOpen(char*, int, int, void*);

	// Token: 0x060003F4 RID: 1012 RVA: 0x000A4E20 File Offset: 0x000A4220
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_OsRead(L_HFILE__*, byte*, uint, void*);

	// Token: 0x060003F5 RID: 1013 RVA: 0x000A4E60 File Offset: 0x000A4260
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern ulong L_OsReadBig(L_HFILE__*, byte*, ulong, void*);

	// Token: 0x060003F6 RID: 1014 RVA: 0x000A4EE0 File Offset: 0x000A42E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_OsWrite(L_HFILE__*, byte*, uint, void*);

	// Token: 0x060003F7 RID: 1015 RVA: 0x000A4F30 File Offset: 0x000A4330
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern ulong L_OsWriteBig(L_HFILE__*, byte*, ulong, void*);

	// Token: 0x060003F8 RID: 1016 RVA: 0x000A4FD0 File Offset: 0x000A43D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_OsSeek(L_HFILE__*, long, int, void*);

	// Token: 0x060003F9 RID: 1017 RVA: 0x000A5020 File Offset: 0x000A4420
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OsClose(L_HFILE__*, void*);

	// Token: 0x060003FA RID: 1018 RVA: 0x000A5040 File Offset: 0x000A4440
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OsDelete(char*);

	// Token: 0x060003FB RID: 1019 RVA: 0x000A5070 File Offset: 0x000A4470
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OsSetFileSize(L_HFILE__*, ulong);

	// Token: 0x060003FC RID: 1020 RVA: 0x000A5230 File Offset: 0x000A4630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_OsGetLastError(int);

	// Token: 0x060003FD RID: 1021 RVA: 0x0010B552 File Offset: 0x0010A952
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetLastError();

	// Token: 0x060003FE RID: 1022 RVA: 0x0010B8A4 File Offset: 0x0010ACA4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteFileW(char*);

	// Token: 0x060003FF RID: 1023 RVA: 0x0010B89E File Offset: 0x0010AC9E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int WriteFile(void*, void*, uint, uint*, _OVERLAPPED*);

	// Token: 0x06000400 RID: 1024 RVA: 0x0010B898 File Offset: 0x0010AC98
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetEndOfFile(void*);

	// Token: 0x06000401 RID: 1025 RVA: 0x0010B892 File Offset: 0x0010AC92
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ReadFile(void*, void*, uint, uint*, _OVERLAPPED*);

	// Token: 0x06000402 RID: 1026 RVA: 0x0010B88C File Offset: 0x0010AC8C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetTempFileNameW(char*, char*, uint, char*);

	// Token: 0x06000403 RID: 1027 RVA: 0x0010B886 File Offset: 0x0010AC86
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateFileW(char*, uint, uint, _SECURITY_ATTRIBUTES*, uint, uint, void*);

	// Token: 0x06000404 RID: 1028 RVA: 0x0010BCCA File Offset: 0x0010B0CA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetNearestPaletteIndex(HPALETTE__*, uint);

	// Token: 0x06000405 RID: 1029 RVA: 0x0010BCC4 File Offset: 0x0010B0C4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint SetPaletteEntries(HPALETTE__*, uint, uint, tagPALETTEENTRY*);

	// Token: 0x06000406 RID: 1030 RVA: 0x0010BCBE File Offset: 0x0010B0BE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetPaletteEntries(HPALETTE__*, uint, uint, tagPALETTEENTRY*);

	// Token: 0x06000407 RID: 1031 RVA: 0x0010BCB8 File Offset: 0x0010B0B8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HPALETTE__* CreatePalette(tagLOGPALETTE*);

	// Token: 0x06000408 RID: 1032 RVA: 0x000A6490 File Offset: 0x000A5890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetOverlayBitmap(_BITMAPHANDLE*, int, _BITMAPHANDLE*, uint);

	// Token: 0x06000409 RID: 1033 RVA: 0x000A6680 File Offset: 0x000A5A80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetOverlayBitmap(_BITMAPHANDLE*, int, _BITMAPHANDLE*, uint, uint);

	// Token: 0x0600040A RID: 1034 RVA: 0x000A6790 File Offset: 0x000A5B90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetOverlayAttributes(_BITMAPHANDLE*, int, _OVERLAYATTRIBUTES*, uint);

	// Token: 0x0600040B RID: 1035 RVA: 0x000A6840 File Offset: 0x000A5C40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetOverlayAttributes(_BITMAPHANDLE*, int, _OVERLAYATTRIBUTES*, uint, uint);

	// Token: 0x0600040C RID: 1036 RVA: 0x000A6A00 File Offset: 0x000A5E00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetOverlayCount(_BITMAPHANDLE*, uint*, uint);

	// Token: 0x0600040D RID: 1037 RVA: 0x000A7B90 File Offset: 0x000A6F90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateBitmapOverlayBits(_BITMAPHANDLE*, int, uint);

	// Token: 0x0600040E RID: 1038 RVA: 0x000A7CD0 File Offset: 0x000A70D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IsGrayScalePalette(tagRGBQUAD*, uint);

	// Token: 0x0600040F RID: 1039 RVA: 0x000A7D90 File Offset: 0x000A7190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IsGrayScaleBitmap(_BITMAPHANDLE*);

	// Token: 0x06000410 RID: 1040 RVA: 0x000A8260 File Offset: 0x000A7660
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapColors(_BITMAPHANDLE*, int, int, tagRGBQUAD*);

	// Token: 0x06000411 RID: 1041 RVA: 0x000A82D0 File Offset: 0x000A76D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagRGBQUAD* L_IntGetFixedPalette(int);

	// Token: 0x06000412 RID: 1042 RVA: 0x000A8350 File Offset: 0x000A7750
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagRGBQUAD* L_IntGetNetscapePalette();

	// Token: 0x06000413 RID: 1043 RVA: 0x000A8360 File Offset: 0x000A7760
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetFixedPalette(tagRGBQUAD*, int);

	// Token: 0x06000414 RID: 1044 RVA: 0x000A84F0 File Offset: 0x000A78F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PutBitmapColors(_BITMAPHANDLE*, int, int, tagRGBQUAD*);

	// Token: 0x06000415 RID: 1045 RVA: 0x000A8650 File Offset: 0x000A7A50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagRGBQUAD* L_CreateGrayPalette(uint);

	// Token: 0x06000416 RID: 1046 RVA: 0x000A86D0 File Offset: 0x000A7AD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateBitmapGrayPalette(_BITMAPHANDLE*);

	// Token: 0x06000417 RID: 1047 RVA: 0x000A8760 File Offset: 0x000A7B60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_DupPalette(HPALETTE__*);

	// Token: 0x06000418 RID: 1048 RVA: 0x000A8830 File Offset: 0x000A7C30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapNewPalette(_BITMAPHANDLE*, tagRGBQUAD*, int);

	// Token: 0x06000419 RID: 1049 RVA: 0x000A88C0 File Offset: 0x000A7CC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyBitmapPalette(_BITMAPHANDLE*, _BITMAPHANDLE*);

	// Token: 0x0600041A RID: 1050 RVA: 0x000A89A0 File Offset: 0x000A7DA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE*);

	// Token: 0x0600041B RID: 1051 RVA: 0x000A89D0 File Offset: 0x000A7DD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagRGBQUAD* L_CreateFixedPalette(uint);

	// Token: 0x0600041C RID: 1052 RVA: 0x000A8A90 File Offset: 0x000A7E90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CompareBitmapToPalette(_BITMAPHANDLE*, tagRGBQUAD*, uint);

	// Token: 0x0600041D RID: 1053 RVA: 0x000A8B20 File Offset: 0x000A7F20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateBitmapFixedPalette(_BITMAPHANDLE*);

	// Token: 0x0600041E RID: 1054 RVA: 0x000A8CF0 File Offset: 0x000A80F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetBitmapPalette(_BITMAPHANDLE*, HPALETTE__*);

	// Token: 0x0600041F RID: 1055 RVA: 0x000A8E40 File Offset: 0x000A8240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_TranslateBitmapColor(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000420 RID: 1056 RVA: 0x000A9050 File Offset: 0x000A8450
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_FindPaletteIndex(tagRGBQUAD*, uint, uint, uint, uint);

	// Token: 0x06000421 RID: 1057 RVA: 0x000AA270 File Offset: 0x000A9670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint IntGetPixelColor(_BITMAPHANDLE*, int, int, byte*);

	// Token: 0x06000422 RID: 1058 RVA: 0x000AAEC0 File Offset: 0x000AA2C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetPixelColor(_BITMAPHANDLE*, int, int);

	// Token: 0x06000423 RID: 1059 RVA: 0x000AAED0 File Offset: 0x000AA2D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int IntPutPixelColor(_BITMAPHANDLE*, int, int, uint, byte*);

	// Token: 0x06000424 RID: 1060 RVA: 0x000ABCC0 File Offset: 0x000AB0C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PutPixelColor(_BITMAPHANDLE*, int, int, uint);

	// Token: 0x06000425 RID: 1061 RVA: 0x000ABCE0 File Offset: 0x000AB0E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPixelData(_BITMAPHANDLE*, void*, int, int, ulong);

	// Token: 0x06000426 RID: 1062 RVA: 0x000ABDB0 File Offset: 0x000AB1B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PutPixelData(_BITMAPHANDLE*, void*, int, int, ulong);

	// Token: 0x06000427 RID: 1063 RVA: 0x000ABE80 File Offset: 0x000AB280
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyPlaybackParms(_BITMAPHANDLE*, _BITMAPHANDLE*);

	// Token: 0x06000428 RID: 1064 RVA: 0x000ABF20 File Offset: 0x000AB320
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_GetFilterIOData(void**, void**, void**, void**, void**);

	// Token: 0x06000429 RID: 1065 RVA: 0x000ABFE0 File Offset: 0x000AB3E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern L_HFILE__* L_RedirectedOpen(char*, int, int);

	// Token: 0x0600042A RID: 1066 RVA: 0x000AC060 File Offset: 0x000AB460
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_RedirectedRead(L_HFILE__*, byte*, uint);

	// Token: 0x0600042B RID: 1067 RVA: 0x000AC0E0 File Offset: 0x000AB4E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern ulong L_RedirectedReadBig(L_HFILE__*, byte*, ulong);

	// Token: 0x0600042C RID: 1068 RVA: 0x000AC160 File Offset: 0x000AB560
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_RedirectedWrite(L_HFILE__*, byte*, uint);

	// Token: 0x0600042D RID: 1069 RVA: 0x000AC1E0 File Offset: 0x000AB5E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern ulong L_RedirectedWriteBig(L_HFILE__*, byte*, ulong);

	// Token: 0x0600042E RID: 1070 RVA: 0x000AC260 File Offset: 0x000AB660
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_RedirectedSeek(L_HFILE__*, long, int);

	// Token: 0x0600042F RID: 1071 RVA: 0x000AC2E0 File Offset: 0x000AB6E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RedirectedClose(L_HFILE__*);

	// Token: 0x06000430 RID: 1072 RVA: 0x000AC360 File Offset: 0x000AB760
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_FilterIO(method*, method*, method*, method*, method*, void**, void**, void**, void**, void**);

	// Token: 0x06000431 RID: 1073 RVA: 0x000AC4C0 File Offset: 0x000AB8C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_RedirectIO(method, method, method, method, method, void*);

	// Token: 0x06000432 RID: 1074 RVA: 0x000AC860 File Offset: 0x000ABC60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartRedirectToBuffer(void**, L_HFILE__**, uint, byte*, ulong);

	// Token: 0x06000433 RID: 1075 RVA: 0x000ACA00 File Offset: 0x000ABE00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopRedirectToBuffer(void*, byte**, ulong*);

	// Token: 0x06000434 RID: 1076 RVA: 0x000AEA10 File Offset: 0x000ADE10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ResampleBitmapInt(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000435 RID: 1077 RVA: 0x000AEA20 File Offset: 0x000ADE20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ResampleBitmap(_BITMAPHANDLE*, int, int);

	// Token: 0x06000436 RID: 1078 RVA: 0x000AEDA0 File Offset: 0x000AE1A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BicubicResampleBitmapInt(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000437 RID: 1079 RVA: 0x000B1B00 File Offset: 0x000B0F00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BicubicResampleBitmap(_BITMAPHANDLE*, int, int);

	// Token: 0x06000438 RID: 1080 RVA: 0x000B3700 File Offset: 0x000B2B00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartResizeBitmap(_BITMAPHANDLE*, int, int, int, tagRGBQUAD*, int, uint, method, void*, void**);

	// Token: 0x06000439 RID: 1081 RVA: 0x000B3820 File Offset: 0x000B2C20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartResizeBitmap2(_BITMAPHANDLE*, int, int, int, tagRGBQUAD*, int, uint, method, void*, void**, int, int);

	// Token: 0x0600043A RID: 1082 RVA: 0x000B7750 File Offset: 0x000B6B50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetResizedRowCol(void*, byte*, int, int, ulong);

	// Token: 0x0600043B RID: 1083 RVA: 0x000B7810 File Offset: 0x000B6C10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopResizeBitmap(void*);

	// Token: 0x0600043C RID: 1084 RVA: 0x000C11A0 File Offset: 0x000C05A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntResizeBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x0600043D RID: 1085 RVA: 0x000C1E90 File Offset: 0x000C1290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ResizeBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x0600043E RID: 1086 RVA: 0x000C2190 File Offset: 0x000C1590
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SizeBitmap(_BITMAPHANDLE*, int, int, uint);

	// Token: 0x0600043F RID: 1087 RVA: 0x000C24B0 File Offset: 0x000C18B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SinValue(int);

	// Token: 0x06000440 RID: 1088 RVA: 0x000C2530 File Offset: 0x000C1930
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_CosValue(int);

	// Token: 0x06000441 RID: 1089 RVA: 0x000C2B90 File Offset: 0x000C1F90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RotateBitmap90(_BITMAPHANDLE*, int, int, int);

	// Token: 0x06000442 RID: 1090 RVA: 0x000C8AD0 File Offset: 0x000C7ED0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntRotateBitmap(_BITMAPHANDLE*, int, uint, uint, int, int, float, float);

	// Token: 0x06000443 RID: 1091 RVA: 0x000C9C70 File Offset: 0x000C9070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RotateBitmap(_BITMAPHANDLE*, int, uint, uint);

	// Token: 0x06000444 RID: 1092 RVA: 0x000C9CC0 File Offset: 0x000C90C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RotateBuffer90(byte*, byte*, int, uint, uint, uint);

	// Token: 0x06000445 RID: 1093 RVA: 0x000CA020 File Offset: 0x000C9420
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RotateBuffer180(byte*, byte*, uint, uint, uint);

	// Token: 0x06000446 RID: 1094 RVA: 0x000CA150 File Offset: 0x000C9550
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE*, int);

	// Token: 0x06000447 RID: 1095 RVA: 0x000CA360 File Offset: 0x000C9760
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RotateBitmapViewPerspective(_BITMAPHANDLE*, int);

	// Token: 0x06000448 RID: 1096 RVA: 0x000CAB70 File Offset: 0x000C9F70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_GetBitmapRow(_BITMAPHANDLE*, byte*, int, ulong);

	// Token: 0x06000449 RID: 1097 RVA: 0x000CACB0 File Offset: 0x000CA0B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_GetBitmapRowCol(_BITMAPHANDLE*, byte*, int, int, ulong);

	// Token: 0x0600044A RID: 1098 RVA: 0x000CAE20 File Offset: 0x000CA220
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_GetBitmapRowColCompressed(_BITMAPHANDLE*, byte*, ushort*, int, int, ulong);

	// Token: 0x0600044B RID: 1099 RVA: 0x000CB000 File Offset: 0x000CA400
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_PutBitmapRowColCompressed(_BITMAPHANDLE*, byte*, ushort*, int, int, uint);

	// Token: 0x0600044C RID: 1100 RVA: 0x000CB150 File Offset: 0x000CA550
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PutBitmapRowCompressed(_BITMAPHANDLE*, byte*, ushort*, uint, uint);

	// Token: 0x0600044D RID: 1101 RVA: 0x000CB2E0 File Offset: 0x000CA6E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapRowCompressed(_BITMAPHANDLE*, byte*, ushort*, uint, uint);

	// Token: 0x0600044E RID: 1102 RVA: 0x000CB460 File Offset: 0x000CA860
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_PutBitmapRow(_BITMAPHANDLE*, byte*, int, ulong);

	// Token: 0x0600044F RID: 1103 RVA: 0x000CB5C0 File Offset: 0x000CA9C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_PutBitmapRowCol(_BITMAPHANDLE*, byte*, int, int, ulong);

	// Token: 0x06000450 RID: 1104 RVA: 0x000CFE00 File Offset: 0x000CF200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PutBitmapRowSegments(_BITMAPHANDLE*, byte*, int, int, uint*, uint, int);

	// Token: 0x06000451 RID: 1105 RVA: 0x000D0B70 File Offset: 0x000CFF70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ExpandRow(ushort*, byte*, uint, int);

	// Token: 0x06000452 RID: 1106 RVA: 0x000D0B90 File Offset: 0x000CFF90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ExpandRows(ushort*, byte*, uint, uint);

	// Token: 0x06000453 RID: 1107 RVA: 0x000D2270 File Offset: 0x000D1670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CompressRow(ushort*, byte*, int, int);

	// Token: 0x06000454 RID: 1108 RVA: 0x000D2340 File Offset: 0x000D1740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CompressRows(ushort*, byte*, uint, uint);

	// Token: 0x06000455 RID: 1109 RVA: 0x000D2560 File Offset: 0x000D1960
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MirrorCompressedBuffer(ushort*, ushort*, uint);

	// Token: 0x06000456 RID: 1110 RVA: 0x000D2610 File Offset: 0x000D1A10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FlipCompressedBuffer(ushort*, ushort*, uint);

	// Token: 0x06000457 RID: 1111 RVA: 0x000D31F0 File Offset: 0x000D25F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern _HEAPDESC* L_HeapInit(ulong);

	// Token: 0x06000458 RID: 1112 RVA: 0x000D32A0 File Offset: 0x000D26A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_HeapTerm(_HEAPDESC*);

	// Token: 0x06000459 RID: 1113 RVA: 0x000D32C0 File Offset: 0x000D26C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_HeapFree(_HEAPDESC*, ulong);

	// Token: 0x0600045A RID: 1114 RVA: 0x000D34F0 File Offset: 0x000D28F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_TrimBitmapHeap(_BITMAPHANDLE*);

	// Token: 0x0600045B RID: 1115 RVA: 0x000D3610 File Offset: 0x000D2A10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GrowBitmapHeap(_BITMAPHANDLE*, ulong);

	// Token: 0x0600045C RID: 1116 RVA: 0x000D36F0 File Offset: 0x000D2AF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SetRowAlphaValues(int, byte*, uint, ushort);

	// Token: 0x0600045D RID: 1117 RVA: 0x000D39D0 File Offset: 0x000D2DD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ConvertToPremultipliedAlpha(int, byte*, uint);

	// Token: 0x0600045E RID: 1118 RVA: 0x000D39E0 File Offset: 0x000D2DE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ConvertFromPremultipliedAlpha(int, byte*, uint);

	// Token: 0x0600045F RID: 1119 RVA: 0x000D5300 File Offset: 0x000D4700
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ScrambleBitmap(_BITMAPHANDLE*, int, int, int, int, uint, uint);

	// Token: 0x06000460 RID: 1120 RVA: 0x0010BF6E File Offset: 0x0010B36E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int rand();

	// Token: 0x06000461 RID: 1121 RVA: 0x0010BF68 File Offset: 0x0010B368
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void srand(uint);

	// Token: 0x06000462 RID: 1122 RVA: 0x000D5450 File Offset: 0x000D4850
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ShearBitmap(_BITMAPHANDLE*, int, int, uint);

	// Token: 0x06000463 RID: 1123 RVA: 0x000D6CB0 File Offset: 0x000D60B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartResize(int, int, int, int, void**);

	// Token: 0x06000464 RID: 1124 RVA: 0x000D6EB0 File Offset: 0x000D62B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_Resize(byte*, int, int, int*, int*, void*);

	// Token: 0x06000465 RID: 1125 RVA: 0x000D70A0 File Offset: 0x000D64A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopResize(void*);

	// Token: 0x06000466 RID: 1126 RVA: 0x000D70C0 File Offset: 0x000D64C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ReverseGetResizedScanLine(int, uint, int, int, int, int, byte*, byte*, int, int, int);

	// Token: 0x06000467 RID: 1127 RVA: 0x000D95D0 File Offset: 0x000D89D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_GetResizedScanLine(int, uint, int, int, int, int, byte*, byte*, int, int, int);

	// Token: 0x06000468 RID: 1128 RVA: 0x000DA210 File Offset: 0x000D9610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_KrnSizeBitmapRgn(_BITMAPHANDLE*, int, int);

	// Token: 0x06000469 RID: 1129 RVA: 0x000DA280 File Offset: 0x000D9680
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern method L_GetStatusCallBack(void**);

	// Token: 0x0600046A RID: 1130 RVA: 0x000DA2F0 File Offset: 0x000D96F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SetStatusCallBack(method, void*, method*, void**);

	// Token: 0x0600046B RID: 1131 RVA: 0x000DA3A0 File Offset: 0x000D97A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern method L_GetCopyStatusCallBack(void**);

	// Token: 0x0600046C RID: 1132 RVA: 0x000DA410 File Offset: 0x000D9810
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SetCopyStatusCallBack(method, void*, method*, void**);

	// Token: 0x0600046D RID: 1133 RVA: 0x000DC200 File Offset: 0x000DB600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_MemoryCopy(void*, void*, ulong);

	// Token: 0x0600046E RID: 1134 RVA: 0x000DC220 File Offset: 0x000DB620
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_MemoryMove(void*, void*, ulong);

	// Token: 0x0600046F RID: 1135 RVA: 0x000DC230 File Offset: 0x000DB630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MemoryCompare(void*, void*, ulong);

	// Token: 0x06000470 RID: 1136 RVA: 0x000DC240 File Offset: 0x000DB640
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MemoryCompareI(void*, void*, ulong);

	// Token: 0x06000471 RID: 1137 RVA: 0x000DC250 File Offset: 0x000DB650
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_MemorySet(void*, int, ulong);

	// Token: 0x06000472 RID: 1138 RVA: 0x000DC260 File Offset: 0x000DB660
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_MemoryChr(void*, int, ulong);

	// Token: 0x06000473 RID: 1139 RVA: 0x000DC360 File Offset: 0x000DB760
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_GetScreenDpiX();

	// Token: 0x06000474 RID: 1140 RVA: 0x000DC370 File Offset: 0x000DB770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_GetScreenDpiY();

	// Token: 0x06000475 RID: 1141 RVA: 0x000DC590 File Offset: 0x000DB990
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_GlobalAlloc(ulong, ulong, int, char*);

	// Token: 0x06000476 RID: 1142 RVA: 0x000DC5C0 File Offset: 0x000DB9C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_GlobalAllocInit(ulong, ulong, int, char*);

	// Token: 0x06000477 RID: 1143 RVA: 0x000DC5F0 File Offset: 0x000DB9F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_GlobalRealloc(void*, ulong, int, char*);

	// Token: 0x06000478 RID: 1144 RVA: 0x000DC620 File Offset: 0x000DBA20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GlobalFree(void*, int, char*);

	// Token: 0x06000479 RID: 1145 RVA: 0x000DC660 File Offset: 0x000DBA60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_LocalAlloc(ulong, ulong, int, char*);

	// Token: 0x0600047A RID: 1146 RVA: 0x000DC690 File Offset: 0x000DBA90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_LocalAllocInit(ulong, ulong, int, char*);

	// Token: 0x0600047B RID: 1147 RVA: 0x000DC6C0 File Offset: 0x000DBAC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_LocalRealloc(void*, ulong, int, char*);

	// Token: 0x0600047C RID: 1148 RVA: 0x000DC710 File Offset: 0x000DBB10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_LocalReallocInit(void*, ulong, int, char*);

	// Token: 0x0600047D RID: 1149 RVA: 0x000DC760 File Offset: 0x000DBB60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_LocalFree(void*, int, char*);

	// Token: 0x0600047E RID: 1150 RVA: 0x000DC770 File Offset: 0x000DBB70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ResourceAdd(RESOURCE_TYPE, void*, int, char*);

	// Token: 0x0600047F RID: 1151 RVA: 0x000DC780 File Offset: 0x000DBB80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ResourceRemove(RESOURCE_TYPE, void*, int, char*);

	// Token: 0x06000480 RID: 1152 RVA: 0x000DC790 File Offset: 0x000DBB90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_ResourceLeakDetect(int);

	// Token: 0x06000481 RID: 1153 RVA: 0x000DC7A0 File Offset: 0x000DBBA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ResourceLeakReport(char*);

	// Token: 0x06000482 RID: 1154 RVA: 0x000DC7B0 File Offset: 0x000DBBB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_ResourceLogStart(uint);

	// Token: 0x06000483 RID: 1155 RVA: 0x000DC7C0 File Offset: 0x000DBBC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ResourceLogStop(char*);

	// Token: 0x06000484 RID: 1156 RVA: 0x000DC7D0 File Offset: 0x000DBBD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_ResourceLog(RESOURCE_LOG_TYPE, ulong, uint, uint, uint, int, char*);

	// Token: 0x06000485 RID: 1157 RVA: 0x000DC7E0 File Offset: 0x000DBBE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_OsAllocHandle(uint, ulong, int, char*);

	// Token: 0x06000486 RID: 1158 RVA: 0x000DC810 File Offset: 0x000DBC10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_OsAllocHandleInit(uint, ulong, int, char*);

	// Token: 0x06000487 RID: 1159 RVA: 0x000DC840 File Offset: 0x000DBC40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_OsReallocHandle(void*, ulong, uint, int, char*);

	// Token: 0x06000488 RID: 1160 RVA: 0x000DC870 File Offset: 0x000DBC70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_OsLockHandle(void*);

	// Token: 0x06000489 RID: 1161 RVA: 0x000DC880 File Offset: 0x000DBC80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OsUnlockHandle(void*);

	// Token: 0x0600048A RID: 1162 RVA: 0x000DC890 File Offset: 0x000DBC90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_OsFreeHandle(void*, int, char*);

	// Token: 0x0600048B RID: 1163 RVA: 0x000DC8A0 File Offset: 0x000DBCA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern sbyte* L_Setlocale(int, sbyte*);

	// Token: 0x0600048C RID: 1164 RVA: 0x000DC8B0 File Offset: 0x000DBCB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateDCA(sbyte*, sbyte*, sbyte*, _devicemodeA*, int, char*);

	// Token: 0x0600048D RID: 1165 RVA: 0x000DC8C0 File Offset: 0x000DBCC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateDCW(char*, char*, char*, _devicemodeW*, int, char*);

	// Token: 0x0600048E RID: 1166 RVA: 0x000DC8D0 File Offset: 0x000DBCD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateCompatibleDC(HDC__*, int, char*);

	// Token: 0x0600048F RID: 1167 RVA: 0x000DC8E0 File Offset: 0x000DBCE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinDeleteDC(HDC__*, int, char*);

	// Token: 0x06000490 RID: 1168 RVA: 0x000DC8F0 File Offset: 0x000DBCF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinGetDC(HWND__*, int, char*);

	// Token: 0x06000491 RID: 1169 RVA: 0x000DC900 File Offset: 0x000DBD00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinGetDCEx(HWND__*, HRGN__*, uint, int, char*);

	// Token: 0x06000492 RID: 1170 RVA: 0x000DC910 File Offset: 0x000DBD10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinGetWindowDC(HWND__*, int, char*);

	// Token: 0x06000493 RID: 1171 RVA: 0x000DC920 File Offset: 0x000DBD20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinReleaseDC(HWND__*, HDC__*, int, char*);

	// Token: 0x06000494 RID: 1172 RVA: 0x000DC930 File Offset: 0x000DBD30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinDeleteObject(void*, int, char*);

	// Token: 0x06000495 RID: 1173 RVA: 0x000DC940 File Offset: 0x000DBD40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinCreateBitmap(int, int, uint, uint, void*, int, char*);

	// Token: 0x06000496 RID: 1174 RVA: 0x000DC960 File Offset: 0x000DBD60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP*, int, char*);

	// Token: 0x06000497 RID: 1175 RVA: 0x000DC970 File Offset: 0x000DBD70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinCreateCompatibleBitmap(HDC__*, int, int, int, char*);

	// Token: 0x06000498 RID: 1176 RVA: 0x000DC980 File Offset: 0x000DBD80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinCreateDIBitmap(HDC__*, tagBITMAPINFOHEADER*, uint, void*, tagBITMAPINFO*, uint, int, char*);

	// Token: 0x06000499 RID: 1177 RVA: 0x000DC9A0 File Offset: 0x000DBDA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinCreateDIBSection(HDC__*, tagBITMAPINFO*, uint, void**, void*, uint, int, char*);

	// Token: 0x0600049A RID: 1178 RVA: 0x000DC9C0 File Offset: 0x000DBDC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinLoadBitmapA(HINSTANCE__*, sbyte*, int, char*);

	// Token: 0x0600049B RID: 1179 RVA: 0x000DC9D0 File Offset: 0x000DBDD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBITMAP__* L_WinLoadBitmapW(HINSTANCE__*, char*, int, char*);

	// Token: 0x0600049C RID: 1180 RVA: 0x000DC9E0 File Offset: 0x000DBDE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinLoadImageA(HINSTANCE__*, sbyte*, uint, int, int, uint, int, char*);

	// Token: 0x0600049D RID: 1181 RVA: 0x000DCA00 File Offset: 0x000DBE00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinLoadImageW(HINSTANCE__*, char*, uint, int, int, uint, int, char*);

	// Token: 0x0600049E RID: 1182 RVA: 0x000DCA20 File Offset: 0x000DBE20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPEN__* L_WinCreatePen(int, int, uint, int, char*);

	// Token: 0x0600049F RID: 1183 RVA: 0x000DCA30 File Offset: 0x000DBE30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPEN__* L_WinCreatePenIndirect(tagLOGPEN*, int, char*);

	// Token: 0x060004A0 RID: 1184 RVA: 0x000DCA40 File Offset: 0x000DBE40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPEN__* L_WinExtCreatePen(uint, uint, tagLOGBRUSH*, uint, uint*, int, char*);

	// Token: 0x060004A1 RID: 1185 RVA: 0x000DCA60 File Offset: 0x000DBE60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH*, int, char*);

	// Token: 0x060004A2 RID: 1186 RVA: 0x000DCA70 File Offset: 0x000DBE70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBRUSH__* L_WinCreateDIBPatternBrushPt(void*, uint, int, char*);

	// Token: 0x060004A3 RID: 1187 RVA: 0x000DCA80 File Offset: 0x000DBE80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBRUSH__* L_WinCreateHatchBrush(int, uint, int, char*);

	// Token: 0x060004A4 RID: 1188 RVA: 0x000DCA90 File Offset: 0x000DBE90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBRUSH__* L_WinCreatePatternBrush(HBITMAP__*, int, char*);

	// Token: 0x060004A5 RID: 1189 RVA: 0x000DCAA0 File Offset: 0x000DBEA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HBRUSH__* L_WinCreateSolidBrush(uint, int, char*);

	// Token: 0x060004A6 RID: 1190 RVA: 0x000DCAB0 File Offset: 0x000DBEB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HPALETTE__* L_WinCreatePalette(tagLOGPALETTE*, int, char*);

	// Token: 0x060004A7 RID: 1191 RVA: 0x000DCAC0 File Offset: 0x000DBEC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HFONT__* L_WinCreateFontA(int, int, int, int, int, uint, uint, uint, uint, uint, uint, uint, uint, sbyte*, int, char*);

	// Token: 0x060004A8 RID: 1192 RVA: 0x000DCB40 File Offset: 0x000DBF40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HFONT__* L_WinCreateFontW(int, int, int, int, int, uint, uint, uint, uint, uint, uint, uint, uint, char*, int, char*);

	// Token: 0x060004A9 RID: 1193 RVA: 0x000DCBC0 File Offset: 0x000DBFC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA*, int, char*);

	// Token: 0x060004AA RID: 1194 RVA: 0x000DCBD0 File Offset: 0x000DBFD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW*, int, char*);

	// Token: 0x060004AB RID: 1195 RVA: 0x000DCBE0 File Offset: 0x000DBFE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreateEllipticRgn(int, int, int, int, int, char*);

	// Token: 0x060004AC RID: 1196 RVA: 0x000DCBF0 File Offset: 0x000DBFF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT*, int, char*);

	// Token: 0x060004AD RID: 1197 RVA: 0x000DCC00 File Offset: 0x000DC000
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreatePolygonRgn(tagPOINT*, int, int, int, char*);

	// Token: 0x060004AE RID: 1198 RVA: 0x000DCC10 File Offset: 0x000DC010
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT*, int*, int, int, int, char*);

	// Token: 0x060004AF RID: 1199 RVA: 0x000DCC20 File Offset: 0x000DC020
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreateRectRgn(int, int, int, int, int, char*);

	// Token: 0x060004B0 RID: 1200 RVA: 0x000DCC30 File Offset: 0x000DC030
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreateRectRgnIndirect(tagRECT*, int, char*);

	// Token: 0x060004B1 RID: 1201 RVA: 0x000DCC40 File Offset: 0x000DC040
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinCreateRoundRectRgn(int, int, int, int, int, int, int, char*);

	// Token: 0x060004B2 RID: 1202 RVA: 0x000DCC60 File Offset: 0x000DC060
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinExtCreateRegion(tagXFORM*, uint, _RGNDATA*, int, char*);

	// Token: 0x060004B3 RID: 1203 RVA: 0x000DCC70 File Offset: 0x000DC070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HRGN__* L_WinPathToRegion(HDC__*, int, char*);

	// Token: 0x060004B4 RID: 1204 RVA: 0x000DCC80 File Offset: 0x000DC080
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinCloseHandle(void*, int, char*);

	// Token: 0x060004B5 RID: 1205 RVA: 0x000DCCA0 File Offset: 0x000DC0A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HWND__* L_WinCreateWindowExA(uint, sbyte*, sbyte*, uint, int, int, int, int, HWND__*, HMENU__*, HINSTANCE__*, void*, int, char*);

	// Token: 0x060004B6 RID: 1206 RVA: 0x000DCD10 File Offset: 0x000DC110
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HWND__* L_WinCreateWindowExW(uint, char*, char*, uint, int, int, int, int, HWND__*, HMENU__*, HINSTANCE__*, void*, int, char*);

	// Token: 0x060004B7 RID: 1207 RVA: 0x000DCD80 File Offset: 0x000DC180
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinDestroyWindow(HWND__*, int, char*);

	// Token: 0x060004B8 RID: 1208 RVA: 0x000DCD90 File Offset: 0x000DC190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__*, DLGTEMPLATE*, HWND__*, method, long, int, char*);

	// Token: 0x060004B9 RID: 1209 RVA: 0x000DCDB0 File Offset: 0x000DC1B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__*, DLGTEMPLATE*, HWND__*, method, long, int, char*);

	// Token: 0x060004BA RID: 1210 RVA: 0x000DCDD0 File Offset: 0x000DC1D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HWND__* L_WinCreateDialogParamA(HINSTANCE__*, sbyte*, HWND__*, method, long, int, char*);

	// Token: 0x060004BB RID: 1211 RVA: 0x000DCDF0 File Offset: 0x000DC1F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HWND__* L_WinCreateDialogParamW(HINSTANCE__*, char*, HWND__*, method, long, int, char*);

	// Token: 0x060004BC RID: 1212 RVA: 0x000DCE10 File Offset: 0x000DC210
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateFileA(sbyte*, uint, uint, _SECURITY_ATTRIBUTES*, uint, uint, void*, int, char*);

	// Token: 0x060004BD RID: 1213 RVA: 0x000DCE40 File Offset: 0x000DC240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateFileW(char*, uint, uint, _SECURITY_ATTRIBUTES*, uint, uint, void*, int, char*);

	// Token: 0x060004BE RID: 1214 RVA: 0x000DCE70 File Offset: 0x000DC270
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateFileMappingA(void*, _SECURITY_ATTRIBUTES*, uint, uint, uint, sbyte*, int, char*);

	// Token: 0x060004BF RID: 1215 RVA: 0x000DCE90 File Offset: 0x000DC290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateFileMappingW(void*, _SECURITY_ATTRIBUTES*, uint, uint, uint, char*, int, char*);

	// Token: 0x060004C0 RID: 1216 RVA: 0x000DCEB0 File Offset: 0x000DC2B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__*, int, char*);

	// Token: 0x060004C1 RID: 1217 RVA: 0x000DCEC0 File Offset: 0x000DC2C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__*, sbyte*, int, char*);

	// Token: 0x060004C2 RID: 1218 RVA: 0x000DCED0 File Offset: 0x000DC2D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__*, char*, int, char*);

	// Token: 0x060004C3 RID: 1219 RVA: 0x000DCEE0 File Offset: 0x000DC2E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateEnhMetaFileA(HDC__*, sbyte*, tagRECT*, sbyte*, int, char*);

	// Token: 0x060004C4 RID: 1220 RVA: 0x000DCEF0 File Offset: 0x000DC2F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateEnhMetaFileW(HDC__*, char*, tagRECT*, char*, int, char*);

	// Token: 0x060004C5 RID: 1221 RVA: 0x000DCF00 File Offset: 0x000DC300
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinDeleteEnhMetaFile(HENHMETAFILE__*, int, char*);

	// Token: 0x060004C6 RID: 1222 RVA: 0x000DCF10 File Offset: 0x000DC310
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte*, int, char*);

	// Token: 0x060004C7 RID: 1223 RVA: 0x000DCF20 File Offset: 0x000DC320
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_WinGetEnhMetaFileW(char*, int, char*);

	// Token: 0x060004C8 RID: 1224 RVA: 0x000DCF30 File Offset: 0x000DC330
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_WinCloseMetaFile(HDC__*, int, char*);

	// Token: 0x060004C9 RID: 1225 RVA: 0x000DCF40 File Offset: 0x000DC340
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__*, sbyte*, int, char*);

	// Token: 0x060004CA RID: 1226 RVA: 0x000DCF50 File Offset: 0x000DC350
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__*, char*, int, char*);

	// Token: 0x060004CB RID: 1227 RVA: 0x000DCF60 File Offset: 0x000DC360
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateMetaFileA(sbyte*, int, char*);

	// Token: 0x060004CC RID: 1228 RVA: 0x000DCF70 File Offset: 0x000DC370
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HDC__* L_WinCreateMetaFileW(char*, int, char*);

	// Token: 0x060004CD RID: 1229 RVA: 0x000DCF80 File Offset: 0x000DC380
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinDeleteMetaFile(HMETAFILE__*, int, char*);

	// Token: 0x060004CE RID: 1230 RVA: 0x000DCF90 File Offset: 0x000DC390
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_WinGetMetaFileA(sbyte*, int, char*);

	// Token: 0x060004CF RID: 1231 RVA: 0x000DCFA0 File Offset: 0x000DC3A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_WinGetMetaFileW(char*, int, char*);

	// Token: 0x060004D0 RID: 1232 RVA: 0x000DCFB0 File Offset: 0x000DC3B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HMETAFILE__* L_WinSetMetaFileBitsEx(uint, byte*, int, char*);

	// Token: 0x060004D1 RID: 1233 RVA: 0x000DCFC0 File Offset: 0x000DC3C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint, byte*, int, char*);

	// Token: 0x060004D2 RID: 1234 RVA: 0x000DCFD0 File Offset: 0x000DC3D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateThread(_SECURITY_ATTRIBUTES*, ulong, method, void*, uint, uint*, int, char*);

	// Token: 0x060004D3 RID: 1235 RVA: 0x000DCFF0 File Offset: 0x000DC3F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateEventA(_SECURITY_ATTRIBUTES*, int, int, sbyte*, int, char*);

	// Token: 0x060004D4 RID: 1236 RVA: 0x000DD000 File Offset: 0x000DC400
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateEventW(_SECURITY_ATTRIBUTES*, int, int, char*, int, char*);

	// Token: 0x060004D5 RID: 1237 RVA: 0x000DD010 File Offset: 0x000DC410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES*, int, sbyte*, int, char*);

	// Token: 0x060004D6 RID: 1238 RVA: 0x000DD020 File Offset: 0x000DC420
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES*, int, char*, int, char*);

	// Token: 0x060004D7 RID: 1239 RVA: 0x000DD030 File Offset: 0x000DC430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WinDuplicateHandle(void*, void*, void*, void**, uint, int, uint, int, char*);

	// Token: 0x060004D8 RID: 1240 RVA: 0x000DD0D0 File Offset: 0x000DC4D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA*);

	// Token: 0x060004D9 RID: 1241 RVA: 0x001096F4 File Offset: 0x00108AF4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern sbyte* what(exception*);

	// Token: 0x060004DA RID: 1242 RVA: 0x0010B8D4 File Offset: 0x0010ACD4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DuplicateHandle(void*, void*, void*, void**, uint, int, uint);

	// Token: 0x060004DB RID: 1243 RVA: 0x0010B8CE File Offset: 0x0010ACCE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateMutexW(_SECURITY_ATTRIBUTES*, int, char*);

	// Token: 0x060004DC RID: 1244 RVA: 0x0010B8C8 File Offset: 0x0010ACC8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateMutexA(_SECURITY_ATTRIBUTES*, int, sbyte*);

	// Token: 0x060004DD RID: 1245 RVA: 0x0010B8C2 File Offset: 0x0010ACC2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateEventA(_SECURITY_ATTRIBUTES*, int, int, sbyte*);

	// Token: 0x060004DE RID: 1246 RVA: 0x0010BDB4 File Offset: 0x0010B1B4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* SetEnhMetaFileBits(uint, byte*);

	// Token: 0x060004DF RID: 1247 RVA: 0x0010BDAE File Offset: 0x0010B1AE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HMETAFILE__* SetMetaFileBitsEx(uint, byte*);

	// Token: 0x060004E0 RID: 1248 RVA: 0x0010BDA8 File Offset: 0x0010B1A8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HMETAFILE__* GetMetaFileW(char*);

	// Token: 0x060004E1 RID: 1249 RVA: 0x0010BDA2 File Offset: 0x0010B1A2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HMETAFILE__* GetMetaFileA(sbyte*);

	// Token: 0x060004E2 RID: 1250 RVA: 0x0010BD9C File Offset: 0x0010B19C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateMetaFileW(char*);

	// Token: 0x060004E3 RID: 1251 RVA: 0x0010BD96 File Offset: 0x0010B196
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateMetaFileA(sbyte*);

	// Token: 0x060004E4 RID: 1252 RVA: 0x0010BD90 File Offset: 0x0010B190
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HMETAFILE__* CopyMetaFileW(HMETAFILE__*, char*);

	// Token: 0x060004E5 RID: 1253 RVA: 0x0010BD8A File Offset: 0x0010B18A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HMETAFILE__* CopyMetaFileA(HMETAFILE__*, sbyte*);

	// Token: 0x060004E6 RID: 1254 RVA: 0x0010BD84 File Offset: 0x0010B184
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* GetEnhMetaFileW(char*);

	// Token: 0x060004E7 RID: 1255 RVA: 0x0010BD7E File Offset: 0x0010B17E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* GetEnhMetaFileA(sbyte*);

	// Token: 0x060004E8 RID: 1256 RVA: 0x0010BD78 File Offset: 0x0010B178
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateEnhMetaFileW(HDC__*, char*, tagRECT*, char*);

	// Token: 0x060004E9 RID: 1257 RVA: 0x0010BD72 File Offset: 0x0010B172
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateEnhMetaFileA(HDC__*, sbyte*, tagRECT*, sbyte*);

	// Token: 0x060004EA RID: 1258 RVA: 0x0010BD6C File Offset: 0x0010B16C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HENHMETAFILE__* CopyEnhMetaFileA(HENHMETAFILE__*, sbyte*);

	// Token: 0x060004EB RID: 1259 RVA: 0x0010B8BC File Offset: 0x0010ACBC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateFileMappingW(void*, _SECURITY_ATTRIBUTES*, uint, uint, uint, char*);

	// Token: 0x060004EC RID: 1260 RVA: 0x0010B8B6 File Offset: 0x0010ACB6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateFileMappingA(void*, _SECURITY_ATTRIBUTES*, uint, uint, uint, sbyte*);

	// Token: 0x060004ED RID: 1261 RVA: 0x0010B8B0 File Offset: 0x0010ACB0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateFileA(sbyte*, uint, uint, _SECURITY_ATTRIBUTES*, uint, uint, void*);

	// Token: 0x060004EE RID: 1262 RVA: 0x0010BB0E File Offset: 0x0010AF0E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* CreateDialogParamW(HINSTANCE__*, char*, HWND__*, method, long);

	// Token: 0x060004EF RID: 1263 RVA: 0x0010BB08 File Offset: 0x0010AF08
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* CreateDialogParamA(HINSTANCE__*, sbyte*, HWND__*, method, long);

	// Token: 0x060004F0 RID: 1264 RVA: 0x0010BB02 File Offset: 0x0010AF02
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* CreateDialogIndirectParamA(HINSTANCE__*, DLGTEMPLATE*, HWND__*, method, long);

	// Token: 0x060004F1 RID: 1265 RVA: 0x0010BAFC File Offset: 0x0010AEFC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* CreateWindowExW(uint, char*, char*, uint, int, int, int, int, HWND__*, HMENU__*, HINSTANCE__*, void*);

	// Token: 0x060004F2 RID: 1266 RVA: 0x0010BAF6 File Offset: 0x0010AEF6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWND__* CreateWindowExA(uint, sbyte*, sbyte*, uint, int, int, int, int, HWND__*, HMENU__*, HINSTANCE__*, void*);

	// Token: 0x060004F3 RID: 1267 RVA: 0x0010BD66 File Offset: 0x0010B166
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* PathToRegion(HDC__*);

	// Token: 0x060004F4 RID: 1268 RVA: 0x0010BD60 File Offset: 0x0010B160
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* ExtCreateRegion(tagXFORM*, uint, _RGNDATA*);

	// Token: 0x060004F5 RID: 1269 RVA: 0x0010BD5A File Offset: 0x0010B15A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreateRoundRectRgn(int, int, int, int, int, int);

	// Token: 0x060004F6 RID: 1270 RVA: 0x0010BD54 File Offset: 0x0010B154
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreateRectRgnIndirect(tagRECT*);

	// Token: 0x060004F7 RID: 1271 RVA: 0x0010BD4E File Offset: 0x0010B14E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreateRectRgn(int, int, int, int);

	// Token: 0x060004F8 RID: 1272 RVA: 0x0010BD48 File Offset: 0x0010B148
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreatePolyPolygonRgn(tagPOINT*, int*, int, int);

	// Token: 0x060004F9 RID: 1273 RVA: 0x0010BD42 File Offset: 0x0010B142
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreatePolygonRgn(tagPOINT*, int, int);

	// Token: 0x060004FA RID: 1274 RVA: 0x0010BD3C File Offset: 0x0010B13C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreateEllipticRgnIndirect(tagRECT*);

	// Token: 0x060004FB RID: 1275 RVA: 0x0010BD36 File Offset: 0x0010B136
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HRGN__* CreateEllipticRgn(int, int, int, int);

	// Token: 0x060004FC RID: 1276 RVA: 0x0010BD30 File Offset: 0x0010B130
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HFONT__* CreateFontIndirectA(tagLOGFONTA*);

	// Token: 0x060004FD RID: 1277 RVA: 0x0010BD2A File Offset: 0x0010B12A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HFONT__* CreateFontW(int, int, int, int, int, uint, uint, uint, uint, uint, uint, uint, uint, char*);

	// Token: 0x060004FE RID: 1278 RVA: 0x0010BD24 File Offset: 0x0010B124
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HFONT__* CreateFontA(int, int, int, int, int, uint, uint, uint, uint, uint, uint, uint, uint, sbyte*);

	// Token: 0x060004FF RID: 1279 RVA: 0x0010BD1E File Offset: 0x0010B11E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBRUSH__* CreateSolidBrush(uint);

	// Token: 0x06000500 RID: 1280 RVA: 0x0010BD18 File Offset: 0x0010B118
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBRUSH__* CreateHatchBrush(int, uint);

	// Token: 0x06000501 RID: 1281 RVA: 0x0010BD12 File Offset: 0x0010B112
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBRUSH__* CreateDIBPatternBrushPt(void*, uint);

	// Token: 0x06000502 RID: 1282 RVA: 0x0010BD0C File Offset: 0x0010B10C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBRUSH__* CreateBrushIndirect(tagLOGBRUSH*);

	// Token: 0x06000503 RID: 1283 RVA: 0x0010BD06 File Offset: 0x0010B106
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HPEN__* ExtCreatePen(uint, uint, tagLOGBRUSH*, uint, uint*);

	// Token: 0x06000504 RID: 1284 RVA: 0x0010BD00 File Offset: 0x0010B100
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HPEN__* CreatePenIndirect(tagLOGPEN*);

	// Token: 0x06000505 RID: 1285 RVA: 0x0010BCFA File Offset: 0x0010B0FA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HPEN__* CreatePen(int, int, uint);

	// Token: 0x06000506 RID: 1286 RVA: 0x0010BAF0 File Offset: 0x0010AEF0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* LoadImageW(HINSTANCE__*, char*, uint, int, int, uint);

	// Token: 0x06000507 RID: 1287 RVA: 0x0010BAEA File Offset: 0x0010AEEA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* LoadImageA(HINSTANCE__*, sbyte*, uint, int, int, uint);

	// Token: 0x06000508 RID: 1288 RVA: 0x0010BAE4 File Offset: 0x0010AEE4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* LoadBitmapW(HINSTANCE__*, char*);

	// Token: 0x06000509 RID: 1289 RVA: 0x0010BADE File Offset: 0x0010AEDE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* LoadBitmapA(HINSTANCE__*, sbyte*);

	// Token: 0x0600050A RID: 1290 RVA: 0x0010BCF4 File Offset: 0x0010B0F4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* CreateDIBSection(HDC__*, tagBITMAPINFO*, uint, void**, void*, uint);

	// Token: 0x0600050B RID: 1291 RVA: 0x0010BCEE File Offset: 0x0010B0EE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* CreateDIBitmap(HDC__*, tagBITMAPINFOHEADER*, uint, void*, tagBITMAPINFO*, uint);

	// Token: 0x0600050C RID: 1292 RVA: 0x0010BCE8 File Offset: 0x0010B0E8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HBITMAP__* CreateBitmapIndirect(tagBITMAP*);

	// Token: 0x0600050D RID: 1293 RVA: 0x0010BAD8 File Offset: 0x0010AED8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* GetWindowDC(HWND__*);

	// Token: 0x0600050E RID: 1294 RVA: 0x0010BAD2 File Offset: 0x0010AED2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* GetDCEx(HWND__*, HRGN__*, uint);

	// Token: 0x0600050F RID: 1295 RVA: 0x0010BCE2 File Offset: 0x0010B0E2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteDC(HDC__*);

	// Token: 0x06000510 RID: 1296 RVA: 0x0010BCDC File Offset: 0x0010B0DC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateCompatibleDC(HDC__*);

	// Token: 0x06000511 RID: 1297 RVA: 0x0010BCD6 File Offset: 0x0010B0D6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateDCW(char*, char*, char*, _devicemodeW*);

	// Token: 0x06000512 RID: 1298 RVA: 0x0010BCD0 File Offset: 0x0010B0D0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* CreateDCA(sbyte*, sbyte*, sbyte*, _devicemodeA*);

	// Token: 0x06000513 RID: 1299 RVA: 0x0010BF92 File Offset: 0x0010B392
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern sbyte* setlocale(int, sbyte*);

	// Token: 0x06000514 RID: 1300 RVA: 0x0010BF8C File Offset: 0x0010B38C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* realloc(void*, ulong);

	// Token: 0x06000515 RID: 1301 RVA: 0x0010B8AA File Offset: 0x0010ACAA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalReAlloc(void*, ulong, uint);

	// Token: 0x06000516 RID: 1302 RVA: 0x0010BF86 File Offset: 0x0010B386
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* malloc(ulong);

	// Token: 0x06000517 RID: 1303 RVA: 0x0010BACC File Offset: 0x0010AECC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ReleaseDC(HWND__*, HDC__*);

	// Token: 0x06000518 RID: 1304 RVA: 0x0010BAC6 File Offset: 0x0010AEC6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HDC__* GetDC(HWND__*);

	// Token: 0x06000519 RID: 1305 RVA: 0x0010BAC0 File Offset: 0x0010AEC0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int MessageBoxW(HWND__*, char*, char*, uint);

	// Token: 0x0600051A RID: 1306 RVA: 0x0010BF80 File Offset: 0x0010B380
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _memicmp(void*, void*, ulong);

	// Token: 0x0600051B RID: 1307 RVA: 0x0010BF7A File Offset: 0x0010B37A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* memmove(void*, void*, ulong);

	// Token: 0x0600051C RID: 1308 RVA: 0x0010BF74 File Offset: 0x0010B374
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* memchr(void*, int, ulong);

	// Token: 0x0600051D RID: 1309 RVA: 0x000DD470 File Offset: 0x000DC870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_TlsAlloc();

	// Token: 0x0600051E RID: 1310 RVA: 0x000DD4F0 File Offset: 0x000DC8F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_TlsSetValue(uint, void*);

	// Token: 0x0600051F RID: 1311 RVA: 0x000DD580 File Offset: 0x000DC980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_TlsGetValue(uint);

	// Token: 0x06000520 RID: 1312 RVA: 0x000DD5F0 File Offset: 0x000DC9F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_TlsFree(uint);

	// Token: 0x06000521 RID: 1313 RVA: 0x000DD6F0 File Offset: 0x000DCAF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern InitLEADTOOLSKernelClass* {ctor}(InitLEADTOOLSKernelClass*);

	// Token: 0x06000522 RID: 1314 RVA: 0x0010B8EC File Offset: 0x0010ACEC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int TlsFree(uint);

	// Token: 0x06000523 RID: 1315 RVA: 0x0010B8E6 File Offset: 0x0010ACE6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* TlsGetValue(uint);

	// Token: 0x06000524 RID: 1316 RVA: 0x0010B8E0 File Offset: 0x0010ACE0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int TlsSetValue(uint, void*);

	// Token: 0x06000525 RID: 1317 RVA: 0x0010B8DA File Offset: 0x0010ACDA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint TlsAlloc();

	// Token: 0x06000526 RID: 1318 RVA: 0x000DDA60 File Offset: 0x000DCE60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyFile(char*, char*, int);

	// Token: 0x06000527 RID: 1319 RVA: 0x000DDBF0 File Offset: 0x000DCFF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_GetGrayParams(int, int, int, int, int*, uint*, int*);

	// Token: 0x06000528 RID: 1320 RVA: 0x000DDC50 File Offset: 0x000DD050
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_InitGrayParams(_BITMAPHANDLE*);

	// Token: 0x06000529 RID: 1321 RVA: 0x000DDD00 File Offset: 0x000DD100
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyGrayParams(_BITMAPHANDLE*, _BITMAPHANDLE*, int);

	// Token: 0x0600052A RID: 1322 RVA: 0x000DDFD0 File Offset: 0x000DD3D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_FreeGrayParams(_BITMAPHANDLE*);

	// Token: 0x0600052B RID: 1323 RVA: 0x000DE020 File Offset: 0x000DD420
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DupBitmapNewDim(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, int, int, int, uint);

	// Token: 0x0600052C RID: 1324 RVA: 0x000DE4E0 File Offset: 0x000DD8E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeDuplicateBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x0600052D RID: 1325 RVA: 0x000DE5F0 File Offset: 0x000DD9F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntBeginCopyBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, uint*);

	// Token: 0x0600052E RID: 1326 RVA: 0x000DE730 File Offset: 0x000DDB30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntEndCopyBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x0600052F RID: 1327 RVA: 0x000DE760 File Offset: 0x000DDB60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntCopyBitmapAccess(_BITMAPHANDLE*, _BITMAPHANDLE*, uint);

	// Token: 0x06000530 RID: 1328 RVA: 0x000DE8D0 File Offset: 0x000DDCD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapCompression(_BITMAPHANDLE*, int);

	// Token: 0x06000531 RID: 1329 RVA: 0x000DEA50 File Offset: 0x000DDE50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ToggleBitmapCompression(_BITMAPHANDLE*);

	// Token: 0x06000532 RID: 1330 RVA: 0x000DEAE0 File Offset: 0x000DDEE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern uint L_SQRT(uint);

	// Token: 0x06000533 RID: 1331 RVA: 0x000DEC20 File Offset: 0x000DE020
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern byte* L_Get1BitOnTable();

	// Token: 0x06000534 RID: 1332 RVA: 0x000DED10 File Offset: 0x000DE110
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ClearNegativePixels(_BITMAPHANDLE*);

	// Token: 0x06000535 RID: 1333 RVA: 0x000DF8C0 File Offset: 0x000DECC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_UpdateBitmapSize(_BITMAPHANDLE*);

	// Token: 0x06000536 RID: 1334 RVA: 0x000DFB10 File Offset: 0x000DEF10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IsBitmapLUTLengthValid(_BITMAPHANDLE*);

	// Token: 0x06000537 RID: 1335 RVA: 0x000DFC00 File Offset: 0x000DF000
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DuplicateLUT(tagRGBQUAD**, uint*, tagL_RGBQUAD16**, uint*, uint);

	// Token: 0x06000538 RID: 1336 RVA: 0x000DFE20 File Offset: 0x000DF220
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE*, int);

	// Token: 0x06000539 RID: 1337 RVA: 0x000DFE50 File Offset: 0x000DF250
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE*);

	// Token: 0x0600053A RID: 1338 RVA: 0x000E0750 File Offset: 0x000DFB50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void ModuleEnterCriticalSection();

	// Token: 0x0600053B RID: 1339 RVA: 0x000E0760 File Offset: 0x000DFB60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void ModuleLeaveCriticalSection();

	// Token: 0x0600053C RID: 1340 RVA: 0x000E10E0 File Offset: 0x000E04E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_WriteEvent(char*, L_EVENT_LEVEL);

	// Token: 0x0600053D RID: 1341 RVA: 0x000EF0B0 File Offset: 0x000EE4B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_LicLibWriteErrorEvent(char*, char*, HINSTANCE__*, char*);

	// Token: 0x0600053E RID: 1342 RVA: 0x000EF010 File Offset: 0x000EE410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_LicLibWriteWarningEvent(char*, char*, HINSTANCE__*, char*);

	// Token: 0x0600053F RID: 1343 RVA: 0x000EEF70 File Offset: 0x000EE370
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_LicLibWriteInfoEvent(char*, char*, HINSTANCE__*, char*);

	// Token: 0x06000540 RID: 1344 RVA: 0x0010B93A File Offset: 0x0010AD3A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* GetCommandLineW();

	// Token: 0x06000541 RID: 1345 RVA: 0x0010B934 File Offset: 0x0010AD34
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int Process32NextW(void*, tagPROCESSENTRY32W*);

	// Token: 0x06000542 RID: 1346 RVA: 0x0010C0F4 File Offset: 0x0010B4F4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetModuleFileNameExW(void*, HINSTANCE__*, char*, uint);

	// Token: 0x06000543 RID: 1347 RVA: 0x0010B92E File Offset: 0x0010AD2E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* OpenProcess(uint, int, uint);

	// Token: 0x06000544 RID: 1348 RVA: 0x0010B528 File Offset: 0x0010A928
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetCurrentProcessId();

	// Token: 0x06000545 RID: 1349 RVA: 0x0010B928 File Offset: 0x0010AD28
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int Process32FirstW(void*, tagPROCESSENTRY32W*);

	// Token: 0x06000546 RID: 1350 RVA: 0x0010B922 File Offset: 0x0010AD22
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateToolhelp32Snapshot(uint, uint);

	// Token: 0x06000547 RID: 1351 RVA: 0x0010BB1A File Offset: 0x0010AF1A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetUserObjectInformationW(void*, int, void*, uint, uint*);

	// Token: 0x06000548 RID: 1352 RVA: 0x0010BB14 File Offset: 0x0010AF14
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HWINSTA__* GetProcessWindowStation();

	// Token: 0x06000549 RID: 1353 RVA: 0x0010BF9E File Offset: 0x0010B39E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int tolower(int);

	// Token: 0x0600054A RID: 1354 RVA: 0x0010B91C File Offset: 0x0010AD1C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetVersionExW(_OSVERSIONINFOW*);

	// Token: 0x0600054B RID: 1355 RVA: 0x0010B916 File Offset: 0x0010AD16
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void OutputDebugStringA(sbyte*);

	// Token: 0x0600054C RID: 1356 RVA: 0x0010BF98 File Offset: 0x0010B398
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern sbyte* strchr(sbyte*, int);

	// Token: 0x0600054D RID: 1357 RVA: 0x0010B910 File Offset: 0x0010AD10
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetFileSizeEx(void*, _LARGE_INTEGER*);

	// Token: 0x0600054E RID: 1358 RVA: 0x0010B90A File Offset: 0x0010AD0A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int FreeLibrary(HINSTANCE__*);

	// Token: 0x0600054F RID: 1359 RVA: 0x0010B904 File Offset: 0x0010AD04
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern method GetProcAddress(HINSTANCE__*, sbyte*);

	// Token: 0x06000550 RID: 1360 RVA: 0x0010B8FE File Offset: 0x0010ACFE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HINSTANCE__* LoadLibraryW(char*);

	// Token: 0x06000551 RID: 1361 RVA: 0x0010B8F8 File Offset: 0x0010ACF8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetDiskFreeSpaceExW(char*, _ULARGE_INTEGER*, _ULARGE_INTEGER*, _ULARGE_INTEGER*);

	// Token: 0x06000552 RID: 1362 RVA: 0x0010B8F2 File Offset: 0x0010ACF2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void SetLastError(uint);

	// Token: 0x06000553 RID: 1363 RVA: 0x0010BDCC File Offset: 0x0010B1CC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int RegQueryValueExW(HKEY__*, char*, uint*, uint*, byte*, uint*);

	// Token: 0x06000554 RID: 1364 RVA: 0x0010BDC6 File Offset: 0x0010B1C6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int RegOpenKeyExW(HKEY__*, char*, uint, uint, HKEY__**);

	// Token: 0x06000555 RID: 1365 RVA: 0x000E1110 File Offset: 0x000E0510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_VersionInfo(_VERSIONINFO*, uint);

	// Token: 0x06000556 RID: 1366 RVA: 0x0010BFA4 File Offset: 0x0010B3A4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcstombs_s(ulong*, sbyte*, ulong, char*, ulong);

	// Token: 0x06000557 RID: 1367 RVA: 0x000E1280 File Offset: 0x000E0680
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetChangeViewPerspectiveParams(int, int, int*, int*);

	// Token: 0x06000558 RID: 1368 RVA: 0x000E1420 File Offset: 0x000E0820
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeRectViewPerspective(int, int, int, int, tagRECT*);

	// Token: 0x06000559 RID: 1369 RVA: 0x000E1510 File Offset: 0x000E0910
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, int, uint);

	// Token: 0x0600055A RID: 1370 RVA: 0x000E16B0 File Offset: 0x000E0AB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapViewPerspective(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, int);

	// Token: 0x0600055B RID: 1371 RVA: 0x000E1860 File Offset: 0x000E0C60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PointFromBitmap(_BITMAPHANDLE*, int, int*, int*);

	// Token: 0x0600055C RID: 1372 RVA: 0x000E18C0 File Offset: 0x000E0CC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PointToBitmap(_BITMAPHANDLE*, int, int*, int*);

	// Token: 0x0600055D RID: 1373 RVA: 0x000E19A0 File Offset: 0x000E0DA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectFromBitmap(_BITMAPHANDLE*, int, tagRECT*);

	// Token: 0x0600055E RID: 1374 RVA: 0x000E1A00 File Offset: 0x000E0E00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RectToBitmap(_BITMAPHANDLE*, int, tagRECT*);

	// Token: 0x0600055F RID: 1375 RVA: 0x000E5EC0 File Offset: 0x000E52C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CombineBitmapWarp(_BITMAPHANDLE*, tagPOINT*, _BITMAPHANDLE*, tagPOINT, int, int, uint);

	// Token: 0x06000560 RID: 1376 RVA: 0x0010BB20 File Offset: 0x0010AF20
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PtInRect(tagRECT*, tagPOINT);

	// Token: 0x06000561 RID: 1377 RVA: 0x000E62D0 File Offset: 0x000E56D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DitherLine(_BITMAPHANDLE*, byte*, byte*);

	// Token: 0x06000562 RID: 1378 RVA: 0x000E9230 File Offset: 0x000E8630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartDitheringExt(_BITMAPHANDLE*, tagRGBQUAD*, uint, int, uint*);

	// Token: 0x06000563 RID: 1379 RVA: 0x000EA010 File Offset: 0x000E9410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopDithering(_BITMAPHANDLE*);

	// Token: 0x06000564 RID: 1380 RVA: 0x000EA120 File Offset: 0x000E9520
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartDithering(_BITMAPHANDLE*, tagRGBQUAD*, uint);

	// Token: 0x04000001 RID: 1 RVA: 0x001171D0 File Offset: 0x001157D0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x001171D8 File Offset: 0x001157D8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x00117160 File Offset: 0x00115760
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x00117158 File Offset: 0x00115758
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00117140 File Offset: 0x00115740
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x00117178 File Offset: 0x00115778
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x00117180 File Offset: 0x00115780
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x00117168 File Offset: 0x00115768
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x001171E0 File Offset: 0x001157E0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x00117150 File Offset: 0x00115750
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x00117148 File Offset: 0x00115748
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x001D3AEB File Offset: 0x001D1CEB
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x001D3AE8 File Offset: 0x001D1CE8
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x001D3AE9 File Offset: 0x001D1CE9
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x001D3AE4 File Offset: 0x001D1CE4
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x0011720C File Offset: 0x0011580C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x00117210 File Offset: 0x00115810
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x001D1044 File Offset: 0x001CF244
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00117208 File Offset: 0x00115808
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x00117214 File Offset: 0x00115814
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x00117218 File Offset: 0x00115818
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x001D1040 File Offset: 0x001CF240
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x001D3AEA File Offset: 0x001D1CEA
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x00117188 File Offset: 0x00115788
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x00117170 File Offset: 0x00115770
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x001D1050 File Offset: 0x001CF250
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x001D1060 File Offset: 0x001CF260
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x001D1070 File Offset: 0x001CF270
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x001D1080 File Offset: 0x001CF280
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x001D1090 File Offset: 0x001CF290
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x001D10A0 File Offset: 0x001CF2A0
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x001D10B0 File Offset: 0x001CF2B0
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x001D10C0 File Offset: 0x001CF2C0
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x001D10D0 File Offset: 0x001CF2D0
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x001D10E0 File Offset: 0x001CF2E0
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x001D10F0 File Offset: 0x001CF2F0
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x001D1190 File Offset: 0x001CF390
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x001D11A0 File Offset: 0x001CF3A0
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x001D11B0 File Offset: 0x001CF3B0
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x001D11C0 File Offset: 0x001CF3C0
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x001D11D0 File Offset: 0x001CF3D0
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x001D11E0 File Offset: 0x001CF3E0
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x001D11F0 File Offset: 0x001CF3F0
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x001D1100 File Offset: 0x001CF300
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x001D1110 File Offset: 0x001CF310
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x001D1120 File Offset: 0x001CF320
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x001D1130 File Offset: 0x001CF330
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x001D1140 File Offset: 0x001CF340
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x001D1200 File Offset: 0x001CF400
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x001D1230 File Offset: 0x001CF430
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x001D1210 File Offset: 0x001CF410
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x001D1220 File Offset: 0x001CF420
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x001D1150 File Offset: 0x001CF350
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x001D1160 File Offset: 0x001CF360
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x001D1170 File Offset: 0x001CF370
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x001D1180 File Offset: 0x001CF380
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x00117220 File Offset: 0x00115820
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x00117228 File Offset: 0x00115828
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66 RVA: 0x001D1298 File Offset: 0x001CF498
	public static method __m2mep@??_M@$$FYMXPEAX_KHP6MX0@Z@Z;

	// Token: 0x04000043 RID: 67 RVA: 0x001D1278 File Offset: 0x001CF478
	public static method __m2mep@?ArrayUnwindFilter@?A0xb5c87e7f@@$$FYAHPEAU_EXCEPTION_POINTERS@@@Z;

	// Token: 0x04000044 RID: 68 RVA: 0x001D1288 File Offset: 0x001CF488
	public static method __m2mep@?__ArrayUnwind@@$$FYMXPEAX_KHP6MX0@Z@Z;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000046 RID: 70
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000047 RID: 71 RVA: 0x001D3CD0 File Offset: 0x001D1ED0
	internal static ulong __exit_list_size;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000049 RID: 73 RVA: 0x001D3CC0 File Offset: 0x001D1EC0
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x0400004A RID: 74 RVA: 0x001D3CC8 File Offset: 0x001D1EC8
	internal unsafe static method* __onexitend_m;

	// Token: 0x0400004B RID: 75
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x0400004C RID: 76
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004D RID: 77 RVA: 0x001D12A8 File Offset: 0x001CF4A8
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x001D13A8 File Offset: 0x001CF5A8
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004F RID: 79 RVA: 0x001D12B8 File Offset: 0x001CF4B8
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x04000050 RID: 80 RVA: 0x001D12C8 File Offset: 0x001CF4C8
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x04000051 RID: 81 RVA: 0x001D12D8 File Offset: 0x001CF4D8
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x001D12E8 File Offset: 0x001CF4E8
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x001D13B8 File Offset: 0x001CF5B8
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x001D12F8 File Offset: 0x001CF4F8
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x001D1308 File Offset: 0x001CF508
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x001D1318 File Offset: 0x001CF518
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x001D1328 File Offset: 0x001CF528
	public static method __m2mep@?__global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x001D1338 File Offset: 0x001CF538
	public static method __m2mep@?__global_unlock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000059 RID: 89 RVA: 0x001D13C8 File Offset: 0x001CF5C8
	public static method __m2mep@?__alloc_global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x001D1348 File Offset: 0x001CF548
	public static method __m2mep@?__dealloc_global_lock@?A0xc4a6f7f0@@$$FYAXXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x001D1358 File Offset: 0x001CF558
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x001D1368 File Offset: 0x001CF568
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005D RID: 93 RVA: 0x001D13D8 File Offset: 0x001CF5D8
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x001D13E8 File Offset: 0x001CF5E8
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005F RID: 95 RVA: 0x001D1378 File Offset: 0x001CF578
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x001D13F8 File Offset: 0x001CF5F8
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x04000061 RID: 97 RVA: 0x001D1388 File Offset: 0x001CF588
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x04000062 RID: 98 RVA: 0x001D1408 File Offset: 0x001CF608
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x001D1398 File Offset: 0x001CF598
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000064 RID: 100 RVA: 0x00117308 File Offset: 0x00115908
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x04000065 RID: 101 RVA: 0x001B8928 File Offset: 0x001B6F28
	internal static _s__RTTICompleteObjectLocator2 ??_R4out_of_range@std@@6B@;

	// Token: 0x04000066 RID: 102 RVA: 0x001D23F0 File Offset: 0x001D05F0
	internal static $_TypeDescriptor$_extraBytes_23 ??_R0?AVout_of_range@std@@@8;

	// Token: 0x04000067 RID: 103 RVA: 0x001D15D0 File Offset: 0x001CF7D0
	internal static $ArrayType$$$BY02Q6AXXZ ??_7bad_alloc@std@@6B@;

	// Token: 0x04000068 RID: 104 RVA: 0x001D1478 File Offset: 0x001CF678
	internal static $ArrayType$$$BY02Q6AXXZ ??_7runtime_error@std@@6B@;

	// Token: 0x04000069 RID: 105 RVA: 0x001B7BC0 File Offset: 0x001B61C0
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@exception@std@@8;

	// Token: 0x0400006A RID: 106 RVA: 0x001B7E30 File Offset: 0x001B6430
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@logic_error@std@@8;

	// Token: 0x0400006B RID: 107 RVA: 0x001B76B0 File Offset: 0x001B5CB0
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2runtime_error@std@@8;

	// Token: 0x0400006C RID: 108 RVA: 0x001D1508 File Offset: 0x001CF708
	internal static $ArrayType$$$BY02Q6AXXZ ??_7failure@ios_base@std@@6B@;

	// Token: 0x0400006D RID: 109 RVA: 0x001B7730 File Offset: 0x001B5D30
	internal static $_s__RTTIBaseClassArray$_extraBytes_24 ??_R2failure@ios_base@std@@8;

	// Token: 0x0400006E RID: 110 RVA: 0x001D1DA8 File Offset: 0x001CFFA8
	internal static $_TypeDescriptor$_extraBytes_20 ??_R0?AVexception@std@@@8;

	// Token: 0x0400006F RID: 111 RVA: 0x001B7BA8 File Offset: 0x001B61A8
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2bad_alloc@std@@8;

	// Token: 0x04000070 RID: 112 RVA: 0x001B7C10 File Offset: 0x001B6210
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@bad_alloc@std@@8;

	// Token: 0x04000071 RID: 113 RVA: 0x001D1518 File Offset: 0x001CF718
	internal static $_TypeDescriptor$_extraBytes_27 ??_R0?AVfailure@ios_base@std@@@8;

	// Token: 0x04000072 RID: 114 RVA: 0x001B8968 File Offset: 0x001B6F68
	internal static $_s__RTTIBaseClassArray$_extraBytes_24 ??_R2out_of_range@std@@8;

	// Token: 0x04000073 RID: 115 RVA: 0x001D1488 File Offset: 0x001CF688
	internal static $_TypeDescriptor$_extraBytes_24 ??_R0?AVruntime_error@std@@@8;

	// Token: 0x04000074 RID: 116 RVA: 0x001B7698 File Offset: 0x001B5C98
	internal static _s__RTTIClassHierarchyDescriptor ??_R3runtime_error@std@@8;

	// Token: 0x04000075 RID: 117 RVA: 0x001D1430 File Offset: 0x001CF630
	internal static $ArrayType$$$BY02Q6AXXZ ??_7logic_error@std@@6B@;

	// Token: 0x04000076 RID: 118 RVA: 0x001B7B90 File Offset: 0x001B6190
	internal static _s__RTTIClassHierarchyDescriptor ??_R3bad_alloc@std@@8;

	// Token: 0x04000077 RID: 119 RVA: 0x001D1618 File Offset: 0x001CF818
	internal static $ArrayType$$$BY02Q6AXXZ ??_7out_of_range@std@@6B@;

	// Token: 0x04000078 RID: 120 RVA: 0x001D1DD0 File Offset: 0x001CFFD0
	internal static $_TypeDescriptor$_extraBytes_20 ??_R0?AVbad_alloc@std@@@8;

	// Token: 0x04000079 RID: 121 RVA: 0x001B7DD8 File Offset: 0x001B63D8
	internal static _s__RTTICompleteObjectLocator2 ??_R4logic_error@std@@6B@;

	// Token: 0x0400007A RID: 122 RVA: 0x001B7C00 File Offset: 0x001B6200
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2exception@std@@8;

	// Token: 0x0400007B RID: 123 RVA: 0x001B76C8 File Offset: 0x001B5CC8
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@runtime_error@std@@8;

	// Token: 0x0400007C RID: 124 RVA: 0x001B7BE8 File Offset: 0x001B61E8
	internal static _s__RTTIClassHierarchyDescriptor ??_R3exception@std@@8;

	// Token: 0x0400007D RID: 125 RVA: 0x001B8950 File Offset: 0x001B6F50
	internal static _s__RTTIClassHierarchyDescriptor ??_R3out_of_range@std@@8;

	// Token: 0x0400007E RID: 126 RVA: 0x001B7750 File Offset: 0x001B5D50
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@failure@ios_base@std@@8;

	// Token: 0x0400007F RID: 127 RVA: 0x001B7E18 File Offset: 0x001B6418
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2logic_error@std@@8;

	// Token: 0x04000080 RID: 128 RVA: 0x001B7E00 File Offset: 0x001B6400
	internal static _s__RTTIClassHierarchyDescriptor ??_R3logic_error@std@@8;

	// Token: 0x04000081 RID: 129 RVA: 0x001D1F78 File Offset: 0x001D0178
	internal static $_TypeDescriptor$_extraBytes_22 ??_R0?AVlogic_error@std@@@8;

	// Token: 0x04000082 RID: 130 RVA: 0x001B7718 File Offset: 0x001B5D18
	internal static _s__RTTIClassHierarchyDescriptor ??_R3failure@ios_base@std@@8;

	// Token: 0x04000083 RID: 131 RVA: 0x001B7B68 File Offset: 0x001B6168
	internal static _s__RTTICompleteObjectLocator2 ??_R4bad_alloc@std@@6B@;

	// Token: 0x04000084 RID: 132 RVA: 0x001B76F0 File Offset: 0x001B5CF0
	internal static _s__RTTICompleteObjectLocator2 ??_R4failure@ios_base@std@@6B@;

	// Token: 0x04000085 RID: 133 RVA: 0x00129DA0 File Offset: 0x001283A0
	internal static _Iosb<int>._Openmode ?binary@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x04000086 RID: 134 RVA: 0x00129D80 File Offset: 0x00128380
	internal static _Iosb<int>._Iostate ?_Hardfail@?$_Iosb@H@std@@2W4_Iostate@12@B;

	// Token: 0x04000087 RID: 135 RVA: 0x00129D74 File Offset: 0x00128374
	internal static _Iosb<int>._Iostate ?eofbit@?$_Iosb@H@std@@2W4_Iostate@12@B;

	// Token: 0x04000088 RID: 136 RVA: 0x00129D90 File Offset: 0x00128390
	internal static _Iosb<int>._Openmode ?app@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x04000089 RID: 137 RVA: 0x00129D28 File Offset: 0x00128328
	internal static _Iosb<int>._Fmtflags ?uppercase@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x0400008A RID: 138 RVA: 0x001D1410 File Offset: 0x001CF610
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400008B RID: 139 RVA: 0x00129D94 File Offset: 0x00128394
	internal static _Iosb<int>._Openmode ?trunc@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x0400008C RID: 140 RVA: 0x00129D20 File Offset: 0x00128320
	internal static _Iosb<int>._Fmtflags ?skipws@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x0400008D RID: 141 RVA: 0x00129D68 File Offset: 0x00128368
	internal static _Iosb<int>._Fmtflags ?basefield@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x0400008E RID: 142 RVA: 0x00129D60 File Offset: 0x00128360
	internal static _Iosb<int>._Fmtflags ?_Stdio@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x0400008F RID: 143 RVA: 0x00129D38 File Offset: 0x00128338
	internal static _Iosb<int>._Fmtflags ?left@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000090 RID: 144 RVA: 0x001D4368 File Offset: 0x001D2568
	internal unsafe static _Fac_node* _Fac_head;

	// Token: 0x04000091 RID: 145 RVA: 0x00129D34 File Offset: 0x00128334
	internal static _Iosb<int>._Fmtflags ?showpos@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000092 RID: 146 RVA: 0x00129D64 File Offset: 0x00128364
	internal static _Iosb<int>._Fmtflags ?adjustfield@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000093 RID: 147 RVA: 0x00129D7C File Offset: 0x0012837C
	internal static _Iosb<int>._Iostate ?badbit@?$_Iosb@H@std@@2W4_Iostate@12@B;

	// Token: 0x04000094 RID: 148 RVA: 0x00129D84 File Offset: 0x00128384
	internal static _Iosb<int>._Openmode ?in@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x04000095 RID: 149 RVA: 0x00129D48 File Offset: 0x00128348
	internal static _Iosb<int>._Fmtflags ?oct@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000096 RID: 150 RVA: 0x00129D4C File Offset: 0x0012834C
	internal static _Iosb<int>._Fmtflags ?hex@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000097 RID: 151 RVA: 0x00129D2C File Offset: 0x0012832C
	internal static _Iosb<int>._Fmtflags ?showbase@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000098 RID: 152 RVA: 0x00129D30 File Offset: 0x00128330
	internal static _Iosb<int>._Fmtflags ?showpoint@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x04000099 RID: 153 RVA: 0x00129D00 File Offset: 0x00128300
	internal static int ?collate@?$_Locbase@H@std@@2HB;

	// Token: 0x0400009A RID: 154 RVA: 0x00129DA4 File Offset: 0x001283A4
	internal static _Iosb<int>._Seekdir ?beg@?$_Iosb@H@std@@2W4_Seekdir@12@B;

	// Token: 0x0400009B RID: 155 RVA: 0x00129D78 File Offset: 0x00128378
	internal static _Iosb<int>._Iostate ?failbit@?$_Iosb@H@std@@2W4_Iostate@12@B;

	// Token: 0x0400009C RID: 156 RVA: 0x00129D24 File Offset: 0x00128324
	internal static _Iosb<int>._Fmtflags ?unitbuf@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x0400009D RID: 157 RVA: 0x00129D3C File Offset: 0x0012833C
	internal static _Iosb<int>._Fmtflags ?right@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x0400009E RID: 158 RVA: 0x00129D04 File Offset: 0x00128304
	internal static int ?ctype@?$_Locbase@H@std@@2HB;

	// Token: 0x0400009F RID: 159 RVA: 0x00129D88 File Offset: 0x00128388
	internal static _Iosb<int>._Openmode ?out@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x040000A0 RID: 160 RVA: 0x00129D40 File Offset: 0x00128340
	internal static _Iosb<int>._Fmtflags ?internal@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000A1 RID: 161 RVA: 0x00129D70 File Offset: 0x00128370
	internal static _Iosb<int>._Iostate ?goodbit@?$_Iosb@H@std@@2W4_Iostate@12@B;

	// Token: 0x040000A2 RID: 162 RVA: 0x00129D5C File Offset: 0x0012835C
	internal static _Iosb<int>._Fmtflags ?boolalpha@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000A3 RID: 163 RVA: 0x00129D8C File Offset: 0x0012838C
	internal static _Iosb<int>._Openmode ?ate@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x040000A4 RID: 164 RVA: 0x00129D18 File Offset: 0x00128318
	internal static int ?all@?$_Locbase@H@std@@2HB;

	// Token: 0x040000A5 RID: 165 RVA: 0x00129D0C File Offset: 0x0012830C
	internal static int ?numeric@?$_Locbase@H@std@@2HB;

	// Token: 0x040000A6 RID: 166 RVA: 0x00129DAC File Offset: 0x001283AC
	internal static _Iosb<int>._Seekdir ?end@?$_Iosb@H@std@@2W4_Seekdir@12@B;

	// Token: 0x040000A7 RID: 167 RVA: 0x00129D9C File Offset: 0x0012839C
	internal static _Iosb<int>._Openmode ?_Noreplace@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x040000A8 RID: 168 RVA: 0x00129DA8 File Offset: 0x001283A8
	internal static _Iosb<int>._Seekdir ?cur@?$_Iosb@H@std@@2W4_Seekdir@12@B;

	// Token: 0x040000A9 RID: 169 RVA: 0x00129D10 File Offset: 0x00128310
	internal static int ?time@?$_Locbase@H@std@@2HB;

	// Token: 0x040000AA RID: 170 RVA: 0x001289F7 File Offset: 0x00126FF7
	internal static bool ?_Value@?$_Is_swap_move@U_Swap_move_tag@std@@@std@@2_NB;

	// Token: 0x040000AB RID: 171 RVA: 0x00129D58 File Offset: 0x00128358
	internal static _Iosb<int>._Fmtflags ?hexfloat@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000AC RID: 172 RVA: 0x00129D14 File Offset: 0x00128314
	internal static int ?messages@?$_Locbase@H@std@@2HB;

	// Token: 0x040000AD RID: 173 RVA: 0x00129D54 File Offset: 0x00128354
	internal static _Iosb<int>._Fmtflags ?fixed@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000AE RID: 174 RVA: 0x00129D1C File Offset: 0x0012831C
	internal static int ?none@?$_Locbase@H@std@@2HB;

	// Token: 0x040000AF RID: 175 RVA: 0x00129D6C File Offset: 0x0012836C
	internal static _Iosb<int>._Fmtflags ?floatfield@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000B0 RID: 176 RVA: 0x00129D98 File Offset: 0x00128398
	internal static _Iosb<int>._Openmode ?_Nocreate@?$_Iosb@H@std@@2W4_Openmode@12@B;

	// Token: 0x040000B1 RID: 177 RVA: 0x00129D50 File Offset: 0x00128350
	internal static _Iosb<int>._Fmtflags ?scientific@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000B2 RID: 178 RVA: 0x00129D08 File Offset: 0x00128308
	internal static int ?monetary@?$_Locbase@H@std@@2HB;

	// Token: 0x040000B3 RID: 179 RVA: 0x00129D44 File Offset: 0x00128344
	internal static _Iosb<int>._Fmtflags ?dec@?$_Iosb@H@std@@2W4_Fmtflags@12@B;

	// Token: 0x040000B4 RID: 180 RVA: 0x001B7670 File Offset: 0x001B5C70
	internal static _s__RTTICompleteObjectLocator2 ??_R4runtime_error@std@@6B@;

	// Token: 0x040000B5 RID: 181 RVA: 0x001B8988 File Offset: 0x001B6F88
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@out_of_range@std@@8;

	// Token: 0x040000B6 RID: 182 RVA: 0x001D15E8 File Offset: 0x001CF7E8
	public static method __m2mep@??1bad_alloc@std@@$$FUEAA@XZ;

	// Token: 0x040000B7 RID: 183 RVA: 0x001D15F8 File Offset: 0x001CF7F8
	public static method __m2mep@??_Ebad_alloc@std@@$$FUEAAPEAXI@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x001D1420 File Offset: 0x001CF620
	public static method __m2mep@??0_Container_base_aux@std@@$$FQEAA@AEBV01@@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x001D1448 File Offset: 0x001CF648
	public static method __m2mep@??1logic_error@std@@$$FUEAA@XZ;

	// Token: 0x040000BA RID: 186 RVA: 0x001D1458 File Offset: 0x001CF658
	public static method __m2mep@?what@logic_error@std@@$$FUEBAPEBDXZ;

	// Token: 0x040000BB RID: 187 RVA: 0x001D1468 File Offset: 0x001CF668
	public static method __m2mep@??_Elogic_error@std@@$$FUEAAPEAXI@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x001D1630 File Offset: 0x001CF830
	public static method __m2mep@??1out_of_range@std@@$$FUEAA@XZ;

	// Token: 0x040000BD RID: 189 RVA: 0x001D1640 File Offset: 0x001CF840
	public static method __m2mep@??_Eout_of_range@std@@$$FUEAAPEAXI@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x001D14B8 File Offset: 0x001CF6B8
	public static method __m2mep@??1runtime_error@std@@$$FUEAA@XZ;

	// Token: 0x040000BF RID: 191 RVA: 0x001D14C8 File Offset: 0x001CF6C8
	public static method __m2mep@?what@runtime_error@std@@$$FUEBAPEBDXZ;

	// Token: 0x040000C0 RID: 192 RVA: 0x001D14D8 File Offset: 0x001CF6D8
	public static method __m2mep@??_Eruntime_error@std@@$$FUEAAPEAXI@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x001D14E8 File Offset: 0x001CF6E8
	public static method __m2mep@??0runtime_error@std@@$$FQEAA@AEBV01@@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x001D1650 File Offset: 0x001CF850
	public static method __m2mep@??0out_of_range@std@@$$FQEAA@AEBV01@@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x001D14F8 File Offset: 0x001CF6F8
	public static method __m2mep@??0logic_error@std@@$$FQEAA@AEBV01@@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x001D1550 File Offset: 0x001CF750
	public static method __m2mep@??1failure@ios_base@std@@$$FUEAA@XZ;

	// Token: 0x040000C5 RID: 197 RVA: 0x001D1560 File Offset: 0x001CF760
	public static method __m2mep@??_Efailure@ios_base@std@@$$FUEAAPEAXI@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x001D1570 File Offset: 0x001CF770
	public static method __m2mep@??0failure@ios_base@std@@$$FQEAA@AEBV012@@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x001D1580 File Offset: 0x001CF780
	public static method __m2mep@?_AtModuleExit_m@@$$FYMXP6MXXZ@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x001D1590 File Offset: 0x001CF790
	public static method __m2mep@??0_Fac_node@std@@$$FQEAA@PEAU01@PEAVfacet@locale@1@@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x001D15A0 File Offset: 0x001CF7A0
	public static method __m2mep@??1_Fac_node@std@@$$FQEAA@XZ;

	// Token: 0x040000CA RID: 202 RVA: 0x001D1660 File Offset: 0x001CF860
	public static method __m2mep@?_Fac_tidy_m@@$$J0YMXXZ;

	// Token: 0x040000CB RID: 203 RVA: 0x001D15B0 File Offset: 0x001CF7B0
	public static method __m2mep@??_G_Fac_node@std@@$$FQEAAPEAXI@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x001D1670 File Offset: 0x001CF870
	public static method __m2mep@?facet_Register_m@facet@locale@std@@$$FCAXPEAV123@@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x001D1680 File Offset: 0x001CF880
	public static method __m2mep@?<MarshalCopy>@?$allocator@D@std@@$$FSMXPEAV12@0@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x001D15C0 File Offset: 0x001CF7C0
	public static method __m2mep@??0?$allocator@D@std@@$$FQEAA@AEBV01@@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x001D1608 File Offset: 0x001CF808
	public static method __m2mep@??0bad_alloc@std@@$$FQEAA@AEBV01@@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x001D1690 File Offset: 0x001CF890
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x001D16A0 File Offset: 0x001CF8A0
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x001D16B0 File Offset: 0x001CF8B0
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x040000D3 RID: 211 RVA: 0x001D16D0 File Offset: 0x001CF8D0
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x001D16C0 File Offset: 0x001CF8C0
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x001D16E0 File Offset: 0x001CF8E0
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x001D16F0 File Offset: 0x001CF8F0
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x001D1700 File Offset: 0x001CF900
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x001172B0 File Offset: 0x001158B0
	internal static $ArrayType$$$BY0CF@$$CBD ??_C@_0CF@LBKIJPKD@SOFTWARE?2Stonewall?219?2CheckLockC@;

	// Token: 0x040000D9 RID: 217 RVA: 0x001172D8 File Offset: 0x001158D8
	internal static $ArrayType$$$BY0CL@$$CBD ??_C@_0CL@HNEGEDPP@SOFTWARE?2Stonewall?219?2BitmapHand@;

	// Token: 0x040000DA RID: 218 RVA: 0x001F086C File Offset: 0x001EEA6C
	internal static uint _uUsage;

	// Token: 0x040000DB RID: 219 RVA: 0x001D49E8 File Offset: 0x001D2BE8
	internal static int __@@_PchSym_@00@UyowUBIUCCCUhlfixvhUovzwBFUwlgmvgUpvimvoUcGEivovzhvurmzoBJCAAIUhgwzucOlyq@;

	// Token: 0x040000DC RID: 220 RVA: 0x001F1168 File Offset: 0x001EF368
	internal static double LT_NaN;

	// Token: 0x040000DD RID: 221 RVA: 0x001260B0 File Offset: 0x001246B0
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x040000DE RID: 222 RVA: 0x00117190 File Offset: 0x00115790
	internal static method LT_NaN$initializer$;

	// Token: 0x040000DF RID: 223 RVA: 0x001D1A18 File Offset: 0x001CFC18
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x040000E0 RID: 224 RVA: 0x001260C0 File Offset: 0x001246C0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@;

	// Token: 0x040000E1 RID: 225 RVA: 0x001D37B8 File Offset: 0x001D19B8
	public static method __m2mep@??$DeleteArray@UtagRGBQUAD@@@LT_Namespace@@$$FYAXHPEA_WPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x001D37A8 File Offset: 0x001D19A8
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x001D3798 File Offset: 0x001D1998
	public static method __m2mep@??$L_CopyMemory@GG@LT_Namespace@@$$FYAXPEAGPEBG_K@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x001D3898 File Offset: 0x001D1A98
	public static method __m2mep@?MyAllocateBitmapCallback@?A0xf9baeb41@Leadtools@@$$FYAHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x001D3788 File Offset: 0x001D1988
	public static method __m2mep@??$L_SetMemory@U_MEMORYSTATUS@@@LT_Namespace@@$$FYAXPEAU_MEMORYSTATUS@@H_K@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x001D3778 File Offset: 0x001D1978
	public static method __m2mep@?PtrToStringChars@@$$FYMPE$CB_WPE$ABVString@System@@@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x0012CF60 File Offset: 0x0012B560
	public unsafe static int** __unep@?MyAllocateBitmapCallback@?A0xf9baeb41@Leadtools@@$$FYAHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x00126108 File Offset: 0x00124708
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@BNGNAGIA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAI?$AAm?$AAa?$AAg?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040000E9 RID: 233 RVA: 0x001F0870 File Offset: 0x001EEA70
	internal static long g_GlobalRasterMemoryUsage;

	// Token: 0x040000EA RID: 234 RVA: 0x001D3768 File Offset: 0x001D1968
	public static method __m2mep@??0?$M2UM@VRasterRegionXForm@Leadtools@@U_RGNXFORM@@@LM_Namespace@@$$FQEAM@PE$AAVRasterRegionXForm@Leadtools@@@Z;

	// Token: 0x040000EB RID: 235 RVA: 0x001D3758 File Offset: 0x001D1958
	public static method __m2mep@?Get@?$M2UM@VRasterRegionXForm@Leadtools@@U_RGNXFORM@@@LM_Namespace@@$$FQEAMPEAU_RGNXFORM@@PE$AAVRasterRegionXForm@Leadtools@@@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x001D3748 File Offset: 0x001D1948
	public static method __m2mep@?Exit@?$M2UM@VRasterRegionXForm@Leadtools@@U_RGNXFORM@@@LM_Namespace@@$$FQEAMXPE$AAVRasterRegionXForm@Leadtools@@@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x001D38E8 File Offset: 0x001D1AE8
	public static method __m2mep@??0?$M2UM@VRasterCurve@Leadtools@@U_CURVE@@@LM_Namespace@@$$FQEAM@PE$AAVRasterCurve@Leadtools@@@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x001D3738 File Offset: 0x001D1938
	public static method __m2mep@?Get@?$M2UM@VRasterCurve@Leadtools@@U_CURVE@@@LM_Namespace@@$$FQEAMPEAU_CURVE@@PE$AAVRasterCurve@Leadtools@@@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x001D3728 File Offset: 0x001D1928
	public static method __m2mep@??0?$M2UM@URasterHsvColor@Leadtools@@U_HSVREF@@@LM_Namespace@@$$FQEAM@PE$AAURasterHsvColor@Leadtools@@@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x001D3718 File Offset: 0x001D1918
	public static method __m2mep@?Get@?$M2UM@URasterHsvColor@Leadtools@@U_HSVREF@@@LM_Namespace@@$$FQEAMPEAU_HSVREF@@PE$AAURasterHsvColor@Leadtools@@@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x001D3708 File Offset: 0x001D1908
	public static method __m2mep@??$L_SetMemory@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@H_K@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x001D36F8 File Offset: 0x001D18F8
	public static method __m2mep@??$L_SetMemory@$$BY0BAA@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAY0BAA@UtagRGBQUAD@@H_K@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x001D36E8 File Offset: 0x001D18E8
	public static method __m2mep@??$L_CopyMemory@UtagRGBQUAD@@U1@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@PEBU1@_K@Z;

	// Token: 0x040000F4 RID: 244 RVA: 0x001D36D8 File Offset: 0x001D18D8
	public static method __m2mep@??$NewSingle@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAPEAU_BITMAPHANDLE@@HPEA_WPEAU1@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x001D36C8 File Offset: 0x001D18C8
	public static method __m2mep@??$DeleteSingle@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXHPEA_WPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x001D36B8 File Offset: 0x001D18B8
	public static method __m2mep@??$NewArray@UtagRGBQUAD@@@LT_Namespace@@$$FYAPEAUtagRGBQUAD@@HPEB_WPEAU1@@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x001D36A8 File Offset: 0x001D18A8
	public static method __m2mep@??$L_CopyMemory@UtagL_RGBQUAD16@@U1@@LT_Namespace@@$$FYAXPEAUtagL_RGBQUAD16@@PEBU1@_K@Z;

	// Token: 0x040000F8 RID: 248 RVA: 0x001D3698 File Offset: 0x001D1898
	public static method __m2mep@??$L_CopyMemory@EG@LT_Namespace@@$$FYAXPEAEPEBG_K@Z;

	// Token: 0x040000F9 RID: 249 RVA: 0x001D3688 File Offset: 0x001D1888
	public static method __m2mep@??$DeleteArray@UtagPOINT@@@LT_Namespace@@$$FYAXHPEA_WPEAUtagPOINT@@@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x001D3678 File Offset: 0x001D1878
	public static method __m2mep@??$DeleteArray@UtagL_RGBQUAD16@@@LT_Namespace@@$$FYAXHPEA_WPEAUtagL_RGBQUAD16@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x001D3668 File Offset: 0x001D1868
	public static method __m2mep@??$L_SetMemory@U_OVERLAYATTRIBUTES@@@LT_Namespace@@$$FYAXPEAU_OVERLAYATTRIBUTES@@H_K@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x00126140 File Offset: 0x00124740
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@NDPJFCB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAo?$AAl?$AAo?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040000FD RID: 253 RVA: 0x001D3658 File Offset: 0x001D1858
	public static method __m2mep@??$NewArray@UtagL_RGBQUAD16@@@LT_Namespace@@$$FYAPEAUtagL_RGBQUAD16@@HPEB_WPEAU1@@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x00126180 File Offset: 0x00124780
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@;

	// Token: 0x040000FF RID: 255 RVA: 0x001261C8 File Offset: 0x001247C8
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@EHNIADNM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAu?$AAr?$AAv?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000100 RID: 256 RVA: 0x001D3648 File Offset: 0x001D1848
	public static method __m2mep@??$NewArray@UtagPOINT@@@LT_Namespace@@$$FYAPEAUtagPOINT@@HPEB_WPEAU1@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x00126200 File Offset: 0x00124800
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@ENJNPKFH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAI?$AAm?$AAa?$AAg?$AAe?$AAR?$AAe?$AAs?$AAi?$AAz?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000102 RID: 258 RVA: 0x001D3638 File Offset: 0x001D1838
	public static method __m2mep@??0RasterImageResizeThunk@Leadtools@@$$FQEAM@PE$AAVRasterImageResize@1@@Z;

	// Token: 0x04000103 RID: 259 RVA: 0x001D3628 File Offset: 0x001D1828
	public static method __m2mep@??1?$Callback2DelegateThunk@VRasterImageResize@Leadtools@@@LM_Namespace@@$$FQEAA@XZ;

	// Token: 0x04000104 RID: 260 RVA: 0x001D38D8 File Offset: 0x001D1AD8
	public static method __m2mep@?SizeCallback@RasterImageResizeThunk@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEHH_KPEAX@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x001D3618 File Offset: 0x001D1818
	public static method __m2mep@??0?$Callback2DelegateThunk@VRasterImageResize@Leadtools@@@LM_Namespace@@$$FQEAM@PE$AAVRasterImageResize@Leadtools@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x001D3608 File Offset: 0x001D1808
	public static method __m2mep@?Receiver@?$Callback2DelegateThunk@VRasterImageResize@Leadtools@@@LM_Namespace@@$$FQEAMPE$AAVRasterImageResize@Leadtools@@XZ;

	// Token: 0x04000107 RID: 263 RVA: 0x001D35F8 File Offset: 0x001D17F8
	public static method __m2mep@?Thunk@?$Callback2DelegateThunk@VRasterImageResize@Leadtools@@@LM_Namespace@@$$FSAPEAV12@PEAX@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x001D35E8 File Offset: 0x001D17E8
	public static method __m2mep@??1?$gcroot@PE$AAVRasterImageResize@Leadtools@@@@$$FQEAA@XZ;

	// Token: 0x04000109 RID: 265 RVA: 0x001D35D8 File Offset: 0x001D17D8
	public static method __m2mep@??0?$gcroot@PE$AAVRasterImageResize@Leadtools@@@@$$FQEAM@PE$AAVRasterImageResize@Leadtools@@@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x001D35C8 File Offset: 0x001D17C8
	public static method __m2mep@??B?$gcroot@PE$AAVRasterImageResize@Leadtools@@@@$$FQEBMPE$AAVRasterImageResize@Leadtools@@XZ;

	// Token: 0x0400010B RID: 267 RVA: 0x001D35B8 File Offset: 0x001D17B8
	public static method __m2mep@??$NewSingle@VRasterImageResizeThunk@Leadtools@@@LT_Namespace@@$$FYAPEAVRasterImageResizeThunk@Leadtools@@HPEA_WPEAV12@@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x001D3888 File Offset: 0x001D1A88
	public static method __m2mep@??$DeleteSingle@VRasterImageResizeThunk@Leadtools@@@LT_Namespace@@$$FYAXHPEA_WPEAVRasterImageResizeThunk@Leadtools@@@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x001D3878 File Offset: 0x001D1A78
	public static method __m2mep@??_GRasterImageResizeThunk@Leadtools@@$$FQEAAPEAXI@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x001D3868 File Offset: 0x001D1A68
	public static method __m2mep@??1RasterImageResizeThunk@Leadtools@@$$FQEAA@XZ;

	// Token: 0x0400010F RID: 271 RVA: 0x0012D5A8 File Offset: 0x0012BBA8
	public unsafe static int** __unep@?SizeCallback@RasterImageResizeThunk@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEHH_KPEAX@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x00126240 File Offset: 0x00124840
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@EHBPHLLH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAP?$AAa?$AAl?$AAe?$AAt?$AAt?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000111 RID: 273 RVA: 0x001D35A8 File Offset: 0x001D17A8
	public static method __m2mep@??$L_SetMemory@_W@LT_Namespace@@$$FYAXPEA_WH_K@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x001B77B8 File Offset: 0x001B5DB8
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2MyString@Leadtools@@8;

	// Token: 0x04000113 RID: 275 RVA: 0x001B77C8 File Offset: 0x001B5DC8
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@MyString@Leadtools@@8;

	// Token: 0x04000114 RID: 276 RVA: 0x001B77A0 File Offset: 0x001B5DA0
	internal static _s__RTTIClassHierarchyDescriptor ??_R3MyString@Leadtools@@8;

	// Token: 0x04000115 RID: 277 RVA: 0x001D1B48 File Offset: 0x001CFD48
	internal static $_TypeDescriptor$_extraBytes_25 ??_R0?AVMyString@Leadtools@@@8;

	// Token: 0x04000116 RID: 278 RVA: 0x001B7778 File Offset: 0x001B5D78
	internal static _s__RTTICompleteObjectLocator2 ??_R4MyString@Leadtools@@6B@;

	// Token: 0x04000117 RID: 279 RVA: 0x001D1B80 File Offset: 0x001CFD80
	internal static $ArrayType$$$BY01Q6AXXZ ??_7MyString@Leadtools@@6B@;

	// Token: 0x04000118 RID: 280 RVA: 0x001D3598 File Offset: 0x001D1798
	public static method __m2mep@??0MyString@Leadtools@@$$FQEAM@PE$AAVString@System@@@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x001D3588 File Offset: 0x001D1788
	public static method __m2mep@??1MyString@Leadtools@@$$FUEAA@XZ;

	// Token: 0x0400011A RID: 282 RVA: 0x001D3858 File Offset: 0x001D1A58
	public static method __m2mep@??_EMyString@Leadtools@@$$FUEAAPEAXI@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x00126278 File Offset: 0x00124878
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FIBCAKKB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAR?$AAe?$AAg?$AAi?$AAo?$AAn?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x0400011C RID: 284 RVA: 0x001D3578 File Offset: 0x001D1778
	public static method __m2mep@??0RasterCommandThunk@ImageProcessing@Leadtools@@$$FQEAM@PE$AAVRasterCommand@12@@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x001D38C8 File Offset: 0x001D1AC8
	public static method __m2mep@?StatusCallback@RasterCommandThunk@ImageProcessing@Leadtools@@$$FSAHHPEAX@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x001D3568 File Offset: 0x001D1768
	public static method __m2mep@??1?$Callback2DelegateThunk@VRasterCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FQEAA@XZ;

	// Token: 0x0400011F RID: 287 RVA: 0x001D3848 File Offset: 0x001D1A48
	public static method __m2mep@??1RasterCommandThunk@ImageProcessing@Leadtools@@$$FQEAA@XZ;

	// Token: 0x04000120 RID: 288 RVA: 0x001D3558 File Offset: 0x001D1758
	public static method __m2mep@??0?$Callback2DelegateThunk@VRasterCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FQEAM@PE$AAVRasterCommand@ImageProcessing@Leadtools@@@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x001D3548 File Offset: 0x001D1748
	public static method __m2mep@?Receiver@?$Callback2DelegateThunk@VRasterCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FQEAMPE$AAVRasterCommand@ImageProcessing@Leadtools@@XZ;

	// Token: 0x04000122 RID: 290 RVA: 0x001D3538 File Offset: 0x001D1738
	public static method __m2mep@?Thunk@?$Callback2DelegateThunk@VRasterCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FSAPEAV12@PEAX@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x001D3528 File Offset: 0x001D1728
	public static method __m2mep@??1?$gcroot@PE$AAVRasterCommand@ImageProcessing@Leadtools@@@@$$FQEAA@XZ;

	// Token: 0x04000124 RID: 292 RVA: 0x001D3518 File Offset: 0x001D1718
	public static method __m2mep@??0?$gcroot@PE$AAVRasterCommand@ImageProcessing@Leadtools@@@@$$FQEAM@PE$AAVRasterCommand@ImageProcessing@Leadtools@@@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x001D3508 File Offset: 0x001D1708
	public static method __m2mep@??B?$gcroot@PE$AAVRasterCommand@ImageProcessing@Leadtools@@@@$$FQEBMPE$AAVRasterCommand@ImageProcessing@Leadtools@@XZ;

	// Token: 0x04000126 RID: 294 RVA: 0x0012D5A0 File Offset: 0x0012BBA0
	public unsafe static int** __unep@?StatusCallback@RasterCommandThunk@ImageProcessing@Leadtools@@$$FSAHHPEAX@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x001262B0 File Offset: 0x001248B0
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@CDMCDMCK@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAU?$AAs?$AAe?$AAr?$AAM?$AAa?$AAt?$AAc?$AAh?$AAT?$AAa?$AAb?$AAl?$AAe?$AA?4?$AAc?$AAp@;

	// Token: 0x04000128 RID: 296 RVA: 0x00126300 File Offset: 0x00124900
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@DCOMMAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAs?$AAo?$AAl?$AAu?$AAt?$AAi?$AAo?$AAn?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4@;

	// Token: 0x04000129 RID: 297 RVA: 0x001D34F8 File Offset: 0x001D16F8
	public static method __m2mep@??0ColorResolutionCommandThunk@ImageProcessing@Leadtools@@$$FQEAM@PE$AAVColorResolutionCommand@12@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x001D38B8 File Offset: 0x001D1AB8
	public static method __m2mep@?ColorResCallback@ColorResolutionCommandThunk@ImageProcessing@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEHPEAX@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x001D34E8 File Offset: 0x001D16E8
	public static method __m2mep@??1?$Callback2DelegateThunk@VColorResolutionCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FQEAA@XZ;

	// Token: 0x0400012C RID: 300 RVA: 0x001D3838 File Offset: 0x001D1A38
	public static method __m2mep@??1ColorResolutionCommandThunk@ImageProcessing@Leadtools@@$$FQEAA@XZ;

	// Token: 0x0400012D RID: 301 RVA: 0x001D34D8 File Offset: 0x001D16D8
	public static method __m2mep@??0?$Callback2DelegateThunk@VColorResolutionCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FQEAM@PE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x001D34C8 File Offset: 0x001D16C8
	public static method __m2mep@?Receiver@?$Callback2DelegateThunk@VColorResolutionCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FQEAMPE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@XZ;

	// Token: 0x0400012F RID: 303 RVA: 0x001D34B8 File Offset: 0x001D16B8
	public static method __m2mep@?Thunk@?$Callback2DelegateThunk@VColorResolutionCommand@ImageProcessing@Leadtools@@@LM_Namespace@@$$FSAPEAV12@PEAX@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x001D34A8 File Offset: 0x001D16A8
	public static method __m2mep@??1?$gcroot@PE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@@@$$FQEAA@XZ;

	// Token: 0x04000131 RID: 305 RVA: 0x001D3498 File Offset: 0x001D1698
	public static method __m2mep@??0?$gcroot@PE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@@@$$FQEAM@PE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@@Z;

	// Token: 0x04000132 RID: 306 RVA: 0x001D3488 File Offset: 0x001D1688
	public static method __m2mep@??B?$gcroot@PE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@@@$$FQEBMPE$AAVColorResolutionCommand@ImageProcessing@Leadtools@@XZ;

	// Token: 0x04000133 RID: 307 RVA: 0x0012D598 File Offset: 0x0012BB98
	public unsafe static int** __unep@?ColorResCallback@ColorResolutionCommandThunk@ImageProcessing@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEHPEAX@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x00126350 File Offset: 0x00124950
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@NGMKOOMA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAr?$AAe?$AAm?$AAu?$AAl?$AAt?$AAi?$AAp?$AAl?$AAy?$AAA?$AAl?$AAp?$AAh?$AAa?$AAV?$AAa?$AAl?$AAu?$AAe?$AAs?$AAC@;

	// Token: 0x04000135 RID: 309 RVA: 0x001263A8 File Offset: 0x001249A8
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@BBKGANIE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAe?$AAn?$AAe?$AAr?$AAa?$AAl?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000136 RID: 310 RVA: 0x001D3478 File Offset: 0x001D1678
	public static method __m2mep@??$NewArray@UtagRECT@@@LT_Namespace@@$$FYAPEAUtagRECT@@HPEB_WPEAU1@@Z;

	// Token: 0x04000137 RID: 311 RVA: 0x001B7830 File Offset: 0x001B5E30
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2ISpellChecker@ltspellchecker@@8;

	// Token: 0x04000138 RID: 312 RVA: 0x001B7840 File Offset: 0x001B5E40
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@ISpellChecker@ltspellchecker@@8;

	// Token: 0x04000139 RID: 313 RVA: 0x001B7818 File Offset: 0x001B5E18
	internal static _s__RTTIClassHierarchyDescriptor ??_R3ISpellChecker@ltspellchecker@@8;

	// Token: 0x0400013A RID: 314 RVA: 0x001D1B88 File Offset: 0x001CFD88
	internal static $_TypeDescriptor$_extraBytes_35 ??_R0?AVISpellChecker@ltspellchecker@@@8;

	// Token: 0x0400013B RID: 315 RVA: 0x001B77F0 File Offset: 0x001B5DF0
	internal static _s__RTTICompleteObjectLocator2 ??_R4ISpellChecker@ltspellchecker@@6B@;

	// Token: 0x0400013C RID: 316 RVA: 0x001D1BC8 File Offset: 0x001CFDC8
	internal static $ArrayType$$$BY0P@Q6AXXZ ??_7ISpellChecker@ltspellchecker@@6B@;

	// Token: 0x0400013D RID: 317 RVA: 0x001D3468 File Offset: 0x001D1668
	public static method __m2mep@??0ISpellChecker@ltspellchecker@@$$FIEAA@XZ;

	// Token: 0x0400013E RID: 318 RVA: 0x001D3458 File Offset: 0x001D1658
	public static method __m2mep@??1ISpellChecker@ltspellchecker@@$$FUEAA@XZ;

	// Token: 0x0400013F RID: 319 RVA: 0x001D3448 File Offset: 0x001D1648
	public static method __m2mep@??0ISpellChecker@ltspellchecker@@$$FQEAA@AEBV01@@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x001D3438 File Offset: 0x001D1638
	public static method __m2mep@??4ISpellChecker@ltspellchecker@@$$FQEAAAEAV01@AEBV01@@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x001D3828 File Offset: 0x001D1A28
	public static method __m2mep@??_GISpellChecker@ltspellchecker@@$$FUEAAPEAXI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x001D3818 File Offset: 0x001D1A18
	public static method __m2mep@??_EISpellChecker@ltspellchecker@@$$FUEAAPEAXI@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x001263E8 File Offset: 0x001249E8
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000144 RID: 324 RVA: 0x001D3428 File Offset: 0x001D1628
	public static method __m2mep@?Open@RasterStreamRedirectThunk@LM_Namespace@@$$FSAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x001D3808 File Offset: 0x001D1A08
	public static method __m2mep@?Read@RasterStreamRedirectThunk@LM_Namespace@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x001D37F8 File Offset: 0x001D19F8
	public static method __m2mep@?Write@RasterStreamRedirectThunk@LM_Namespace@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x001D3418 File Offset: 0x001D1618
	public static method __m2mep@?Seek@RasterStreamRedirectThunk@LM_Namespace@@$$FSA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x001D3408 File Offset: 0x001D1608
	public static method __m2mep@?Close@RasterStreamRedirectThunk@LM_Namespace@@$$FSAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x001D33F8 File Offset: 0x001D15F8
	public static method __m2mep@?Receiver@?$Callback2DelegateThunk@VRasterStreamRedirects@Internal@Leadtools@@@LM_Namespace@@$$FQEAMPE$AAVRasterStreamRedirects@Internal@Leadtools@@XZ;

	// Token: 0x0400014A RID: 330 RVA: 0x001D33E8 File Offset: 0x001D15E8
	public static method __m2mep@?Thunk@?$Callback2DelegateThunk@VRasterStreamRedirects@Internal@Leadtools@@@LM_Namespace@@$$FSAPEAV12@PEAX@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x001D33D8 File Offset: 0x001D15D8
	public static method __m2mep@??B?$gcroot@PE$AAVRasterStreamRedirects@Internal@Leadtools@@@@$$FQEBMPE$AAVRasterStreamRedirects@Internal@Leadtools@@XZ;

	// Token: 0x0400014C RID: 332 RVA: 0x0012CF38 File Offset: 0x0012B538
	public unsafe static int** __unep@?Close@RasterStreamRedirectThunk@LM_Namespace@@$$FSAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x0012CF40 File Offset: 0x0012B540
	public unsafe static int** __unep@?Seek@RasterStreamRedirectThunk@LM_Namespace@@$$FSA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x0012CF58 File Offset: 0x0012B558
	public unsafe static int** __unep@?Open@RasterStreamRedirectThunk@LM_Namespace@@$$FSAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x0012CF48 File Offset: 0x0012B548
	public unsafe static int** __unep@?Write@RasterStreamRedirectThunk@LM_Namespace@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x0012CF50 File Offset: 0x0012B550
	public unsafe static int** __unep@?Read@RasterStreamRedirectThunk@LM_Namespace@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x00126420 File Offset: 0x00124A20
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@HBBCCBIL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAT?$AAh?$AAr?$AAe?$AAa?$AAd?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000152 RID: 338 RVA: 0x001D33C8 File Offset: 0x001D15C8
	public static method __m2mep@??$NewArray@PEAX@LT_Namespace@@$$FYAPEAPEAXHPEB_WPEAPEAX@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x001D33B8 File Offset: 0x001D15B8
	public static method __m2mep@??$DeleteArray@PEAX@LT_Namespace@@$$FYAXHPEA_WPEAPEAX@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x001D33A8 File Offset: 0x001D15A8
	public static method __m2mep@?DispatchMessage@@$$J0YA_JPEBUtagMSG@@@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x00126078 File Offset: 0x00124678
	internal static L_MATRIX s_LeadMatrix_Identity;

	// Token: 0x04000156 RID: 342 RVA: 0x001D3398 File Offset: 0x001D1598
	public static method __m2mep@??$L_CopyMemory@UL_MATRIX@@U1@@LT_Namespace@@$$FYAXPEAUL_MATRIX@@PEBU1@_K@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x00126050 File Offset: 0x00124650
	internal static L_RECTD _emptyRect;

	// Token: 0x04000158 RID: 344 RVA: 0x00126040 File Offset: 0x00124640
	internal static L_SIZED _emptySize;

	// Token: 0x04000159 RID: 345 RVA: 0x001F1178 File Offset: 0x001EF378
	internal static L_POINTD _emptyPoint;

	// Token: 0x0400015A RID: 346 RVA: 0x001171A0 File Offset: 0x001157A0
	internal static method _emptyPoint$initializer$;

	// Token: 0x0400015B RID: 347 RVA: 0x00126070 File Offset: 0x00124670
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400015C RID: 348 RVA: 0x001F1170 File Offset: 0x001EF370
	internal static double LT_NaN;

	// Token: 0x0400015D RID: 349 RVA: 0x00117198 File Offset: 0x00115798
	internal static method LT_NaN$initializer$;

	// Token: 0x0400015E RID: 350 RVA: 0x00126460 File Offset: 0x00124A60
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@PLCKMDBF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAe?$AAz?$AAi?$AAe?$AAr?$AA?4?$AAc?$AAp@;

	// Token: 0x0400015F RID: 351 RVA: 0x001264B0 File Offset: 0x00124AB0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@DHNIHMPK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAa?$AAp?$AAt?$AAu?$AAr?$AAe?$AA?4?$AAc@;

	// Token: 0x04000160 RID: 352 RVA: 0x001264F8 File Offset: 0x00124AF8
	internal static $ArrayType$$$BY0BF@$$CB_W ??_C@_1CK@FJMGAODA@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?5?$AA8?$AA?4?$AA0?$AA?5?$AAR?$AAe?$AAg?$AAi?$AAo?$AAn?$AA?$AA@;

	// Token: 0x04000161 RID: 353 RVA: 0x00126530 File Offset: 0x00124B30
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@EBIEMNBE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAl?$AAi?$AAp?$AAB?$AAr?$AAd?$AA?4?$AAc@;

	// Token: 0x04000162 RID: 354 RVA: 0x001E2AB4 File Offset: 0x001E0CB4
	internal static uint cfLeadRgnMask;

	// Token: 0x04000163 RID: 355 RVA: 0x001D3388 File Offset: 0x001D1588
	public static method __m2mep@?abs@@$$FYAJJ@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x00126580 File Offset: 0x00124B80
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@KNJKLMNJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAp?$AAc?$AA?4@;

	// Token: 0x04000165 RID: 357 RVA: 0x001265C8 File Offset: 0x00124BC8
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@GPLHCKPG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAd?$AAb?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000166 RID: 358 RVA: 0x001D3378 File Offset: 0x001D1578
	public static method __m2mep@??$L_CopyMemory@UtagBITMAPINFOHEADER@@U_BITMAPINFO3@@@LT_Namespace@@$$FYAXPEAUtagBITMAPINFOHEADER@@PEBU_BITMAPINFO3@@_K@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x001D3368 File Offset: 0x001D1568
	public static method __m2mep@?GetObject@@$$J0YAHPEAXH0@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x00126610 File Offset: 0x00124C10
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@PLHGIAML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAs?$AAG?$AAd?$AAi?$AAP?$AAl?$AAu@;

	// Token: 0x04000169 RID: 361 RVA: 0x001B7920 File Offset: 0x001B5F20
	internal static $_s__RTTIBaseClassArray$_extraBytes_24 ??_R2SolidBrush@Gdiplus@@8;

	// Token: 0x0400016A RID: 362 RVA: 0x001B79D0 File Offset: 0x001B5FD0
	internal static $_s__RTTIBaseClassArray$_extraBytes_24 ??_R2Bitmap@Gdiplus@@8;

	// Token: 0x0400016B RID: 363 RVA: 0x001B7A30 File Offset: 0x001B6030
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2Image@Gdiplus@@8;

	// Token: 0x0400016C RID: 364 RVA: 0x001B7AB0 File Offset: 0x001B60B0
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2Brush@Gdiplus@@8;

	// Token: 0x0400016D RID: 365 RVA: 0x001B7B08 File Offset: 0x001B6108
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2GdiplusBase@Gdiplus@@8;

	// Token: 0x0400016E RID: 366 RVA: 0x001B7940 File Offset: 0x001B5F40
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@SolidBrush@Gdiplus@@8;

	// Token: 0x0400016F RID: 367 RVA: 0x001B7A48 File Offset: 0x001B6048
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@Bitmap@Gdiplus@@8;

	// Token: 0x04000170 RID: 368 RVA: 0x001B79F0 File Offset: 0x001B5FF0
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@Image@Gdiplus@@8;

	// Token: 0x04000171 RID: 369 RVA: 0x001B7AC8 File Offset: 0x001B60C8
	internal static _s__RTTIBaseClassDescriptor2 ??_R17?0A@EA@GdiplusBase@Gdiplus@@8;

	// Token: 0x04000172 RID: 370 RVA: 0x001B7B40 File Offset: 0x001B6140
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@Brush@Gdiplus@@8;

	// Token: 0x04000173 RID: 371 RVA: 0x001B7B18 File Offset: 0x001B6118
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@GdiplusBase@Gdiplus@@8;

	// Token: 0x04000174 RID: 372 RVA: 0x001B7908 File Offset: 0x001B5F08
	internal static _s__RTTIClassHierarchyDescriptor ??_R3SolidBrush@Gdiplus@@8;

	// Token: 0x04000175 RID: 373 RVA: 0x001D1C60 File Offset: 0x001CFE60
	internal static $_TypeDescriptor$_extraBytes_25 ??_R0?AVSolidBrush@Gdiplus@@@8;

	// Token: 0x04000176 RID: 374 RVA: 0x001B7A18 File Offset: 0x001B6018
	internal static _s__RTTIClassHierarchyDescriptor ??_R3Image@Gdiplus@@8;

	// Token: 0x04000177 RID: 375 RVA: 0x001D1C90 File Offset: 0x001CFE90
	internal static $_TypeDescriptor$_extraBytes_20 ??_R0?AVImage@Gdiplus@@@8;

	// Token: 0x04000178 RID: 376 RVA: 0x001B79B8 File Offset: 0x001B5FB8
	internal static _s__RTTIClassHierarchyDescriptor ??_R3Bitmap@Gdiplus@@8;

	// Token: 0x04000179 RID: 377 RVA: 0x001D1CB8 File Offset: 0x001CFEB8
	internal static $_TypeDescriptor$_extraBytes_21 ??_R0?AVBitmap@Gdiplus@@@8;

	// Token: 0x0400017A RID: 378 RVA: 0x001B7AF0 File Offset: 0x001B60F0
	internal static _s__RTTIClassHierarchyDescriptor ??_R3GdiplusBase@Gdiplus@@8;

	// Token: 0x0400017B RID: 379 RVA: 0x001D1CE0 File Offset: 0x001CFEE0
	internal static $_TypeDescriptor$_extraBytes_26 ??_R0?AVGdiplusBase@Gdiplus@@@8;

	// Token: 0x0400017C RID: 380 RVA: 0x001B7A98 File Offset: 0x001B6098
	internal static _s__RTTIClassHierarchyDescriptor ??_R3Brush@Gdiplus@@8;

	// Token: 0x0400017D RID: 381 RVA: 0x001D1D10 File Offset: 0x001CFF10
	internal static $_TypeDescriptor$_extraBytes_20 ??_R0?AVBrush@Gdiplus@@@8;

	// Token: 0x0400017E RID: 382 RVA: 0x001B78E0 File Offset: 0x001B5EE0
	internal static _s__RTTICompleteObjectLocator2 ??_R4SolidBrush@Gdiplus@@6B@;

	// Token: 0x0400017F RID: 383 RVA: 0x001B7968 File Offset: 0x001B5F68
	internal static _s__RTTICompleteObjectLocator2 ??_R4Image@Gdiplus@@6B@;

	// Token: 0x04000180 RID: 384 RVA: 0x001B7990 File Offset: 0x001B5F90
	internal static _s__RTTICompleteObjectLocator2 ??_R4Bitmap@Gdiplus@@6B@;

	// Token: 0x04000181 RID: 385 RVA: 0x001B7A70 File Offset: 0x001B6070
	internal static _s__RTTICompleteObjectLocator2 ??_R4Brush@Gdiplus@@6B@;

	// Token: 0x04000182 RID: 386 RVA: 0x001E2B48 File Offset: 0x001E0D48
	internal static Status _gdiPlusStatus;

	// Token: 0x04000183 RID: 387 RVA: 0x001E2B50 File Offset: 0x001E0D50
	internal static GdiplusStartupOutput _gdiPlusOutput;

	// Token: 0x04000184 RID: 388 RVA: 0x001F1188 File Offset: 0x001EF388
	internal static GdiplusStartupInput _gdiPlusInput;

	// Token: 0x04000185 RID: 389 RVA: 0x001171B0 File Offset: 0x001157B0
	internal static method _gdiPlusInput$initializer$;

	// Token: 0x04000186 RID: 390 RVA: 0x001F08E8 File Offset: 0x001EEAE8
	internal static ulong _gdiPlusToken;

	// Token: 0x04000187 RID: 391 RVA: 0x001F08E0 File Offset: 0x001EEAE0
	internal static bool _gdiPlusIsCreated;

	// Token: 0x04000188 RID: 392 RVA: 0x001D1AD8 File Offset: 0x001CFCD8
	internal static LTCriticalSection _gdiPlusCriticalSection;

	// Token: 0x04000189 RID: 393 RVA: 0x001171A8 File Offset: 0x001157A8
	internal static method _gdiPlusCriticalSection$initializer$;

	// Token: 0x0400018A RID: 394 RVA: 0x001D1C38 File Offset: 0x001CFE38
	internal static $_TypeDescriptor$_extraBytes_24 ??_R0?AVLTCriticalSection@@@8;

	// Token: 0x0400018B RID: 395 RVA: 0x001B78B8 File Offset: 0x001B5EB8
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@LTCriticalSection@@8;

	// Token: 0x0400018C RID: 396 RVA: 0x001B78A8 File Offset: 0x001B5EA8
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2LTCriticalSection@@8;

	// Token: 0x0400018D RID: 397 RVA: 0x001B7890 File Offset: 0x001B5E90
	internal static _s__RTTIClassHierarchyDescriptor ??_R3LTCriticalSection@@8;

	// Token: 0x0400018E RID: 398 RVA: 0x001B7868 File Offset: 0x001B5E68
	internal static _s__RTTICompleteObjectLocator2 ??_R4LTCriticalSection@@6B@;

	// Token: 0x0400018F RID: 399 RVA: 0x001D1DA0 File Offset: 0x001CFFA0
	internal static $ArrayType$$$BY01Q6AXXZ ??_7LTCriticalSection@@6B@;

	// Token: 0x04000190 RID: 400 RVA: 0x001D1D58 File Offset: 0x001CFF58
	internal static $ArrayType$$$BY02Q6AXXZ ??_7Bitmap@Gdiplus@@6B@;

	// Token: 0x04000191 RID: 401 RVA: 0x001F08D0 File Offset: 0x001EEAD0
	internal static $ArrayType$$$BY0BA@E GenericDefaultStringFormatBuffer;

	// Token: 0x04000192 RID: 402 RVA: 0x001F08C0 File Offset: 0x001EEAC0
	internal static $ArrayType$$$BY0BA@E GenericTypographicStringFormatBuffer;

	// Token: 0x04000193 RID: 403 RVA: 0x001D1D88 File Offset: 0x001CFF88
	internal static $ArrayType$$$BY02Q6AXXZ ??_7SolidBrush@Gdiplus@@6B@;

	// Token: 0x04000194 RID: 404 RVA: 0x001D1D40 File Offset: 0x001CFF40
	internal static $ArrayType$$$BY02Q6AXXZ ??_7Brush@Gdiplus@@6B@;

	// Token: 0x04000195 RID: 405 RVA: 0x001D1D70 File Offset: 0x001CFF70
	internal static $ArrayType$$$BY02Q6AXXZ ??_7Image@Gdiplus@@6B@;

	// Token: 0x04000196 RID: 406 RVA: 0x001F08B0 File Offset: 0x001EEAB0
	internal static $ArrayType$$$BY0BA@E GenericMonospaceFontFamilyBuffer;

	// Token: 0x04000197 RID: 407 RVA: 0x001F08A0 File Offset: 0x001EEAA0
	internal static $ArrayType$$$BY0BA@E GenericSerifFontFamilyBuffer;

	// Token: 0x04000198 RID: 408 RVA: 0x001F0890 File Offset: 0x001EEA90
	internal static $ArrayType$$$BY0BA@E GenericSansSerifFontFamilyBuffer;

	// Token: 0x04000199 RID: 409 RVA: 0x001F0888 File Offset: 0x001EEA88
	internal unsafe static FontFamily* GenericMonospaceFontFamily;

	// Token: 0x0400019A RID: 410 RVA: 0x001F0880 File Offset: 0x001EEA80
	internal unsafe static FontFamily* GenericSerifFontFamily;

	// Token: 0x0400019B RID: 411 RVA: 0x001F0878 File Offset: 0x001EEA78
	internal unsafe static FontFamily* GenericSansSerifFontFamily;

	// Token: 0x0400019C RID: 412 RVA: 0x001D3358 File Offset: 0x001D1558
	public static method __m2mep@??$DeleteSingle@VBitmap@Gdiplus@@@LT_Namespace@@$$FYAXHPEA_WPEAVBitmap@Gdiplus@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x001D3348 File Offset: 0x001D1548
	public static method __m2mep@??$L_SetMemory@U_PAINTCALLBACKDATA@@@LT_Namespace@@$$FYAXPEAU_PAINTCALLBACKDATA@@H_K@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x001D3338 File Offset: 0x001D1538
	public static method __m2mep@??$DeleteSingle@VGraphics@Gdiplus@@@LT_Namespace@@$$FYAXHPEA_WPEAVGraphics@Gdiplus@@@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x001D3328 File Offset: 0x001D1528
	public static method __m2mep@??$DeleteSingle@VImageAttributes@Gdiplus@@@LT_Namespace@@$$FYAXHPEA_WPEAVImageAttributes@Gdiplus@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x001D3318 File Offset: 0x001D1518
	public static method __m2mep@??$NewSingle@VGdiPlusPaintCallbacks@@@LT_Namespace@@$$FYAPEAVGdiPlusPaintCallbacks@@HPEA_WPEAV1@@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x001D3308 File Offset: 0x001D1508
	public static method __m2mep@??$DeleteSingle@VGdiPlusPaintCallbacks@@@LT_Namespace@@$$FYAXHPEA_WPEAVGdiPlusPaintCallbacks@@@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x001D32F8 File Offset: 0x001D14F8
	public static method __m2mep@?Leave@LTCriticalSection@@$$FQEAAXXZ;

	// Token: 0x040001A3 RID: 419 RVA: 0x001D32E8 File Offset: 0x001D14E8
	public static method __m2mep@?Enter@LTCriticalSection@@$$FQEAAXXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x001D32D8 File Offset: 0x001D14D8
	public static method __m2mep@??1LTCriticalSection@@$$FUEAA@XZ;

	// Token: 0x040001A5 RID: 421 RVA: 0x001D37E8 File Offset: 0x001D19E8
	public static method __m2mep@??_ELTCriticalSection@@$$FUEAAPEAXI@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x001D32C8 File Offset: 0x001D14C8
	public static method __m2mep@??0LTCriticalSection@@$$FQEAA@XZ;

	// Token: 0x040001A7 RID: 423 RVA: 0x00126660 File Offset: 0x00124C60
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@HCAIEGFH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAs?$AAP?$AAa?$AAl?$AA?4?$AAc?$AAp@;

	// Token: 0x040001A8 RID: 424 RVA: 0x001F11C8 File Offset: 0x001EF3C8
	internal static int ?bForceDibInfo@?1??L_GetDibInfo@@YAHPEAUHDC__@@PEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@IPEAU_PAINTDIBINFO@@@Z@4HA;

	// Token: 0x040001A9 RID: 425 RVA: 0x001D32B8 File Offset: 0x001D14B8
	public static method __m2mep@??$L_SetMemory@U_PAINTDIBINFO@@@LT_Namespace@@$$FYAXPEAU_PAINTDIBINFO@@H_K@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x001266B0 File Offset: 0x00124CB0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@DDBPHOML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAs?$AAp?$AAl?$AAa?$AAy?$AA?4?$AAc@;

	// Token: 0x040001AB RID: 427 RVA: 0x00126000 File Offset: 0x00124600
	internal static $ArrayType$$$BY0EA@$$CBE ViewMatrix;

	// Token: 0x040001AC RID: 428 RVA: 0x00125FC0 File Offset: 0x001245C0
	internal static $ArrayType$$$BY0EA@$$CBE PrintMatrix;

	// Token: 0x040001AD RID: 429 RVA: 0x001257C0 File Offset: 0x00123DC0
	internal static $ArrayType$$$BY0IAA@$$CBE GrayTable;

	// Token: 0x040001AE RID: 430 RVA: 0x001D1960 File Offset: 0x001CFB60
	internal static _PAINTCALLBACKDATA DefaultPaintCallbackData;

	// Token: 0x040001AF RID: 431 RVA: 0x001D32A8 File Offset: 0x001D14A8
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x001D3298 File Offset: 0x001D1498
	public static method __m2mep@??$L_CopyMemory@U_BMISTRUCT@@U1@@LT_Namespace@@$$FYAXPEAU_BMISTRUCT@@PEBU1@_K@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x001D3288 File Offset: 0x001D1488
	public static method __m2mep@??$L_SetMemory@I@LT_Namespace@@$$FYAXPEAIH_K@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x001D3278 File Offset: 0x001D1478
	public static method __m2mep@??$L_SetMemory@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@H_K@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x001D3268 File Offset: 0x001D1468
	public static method __m2mep@??$L_CopyMemory@U_PAINTCALLBACKDATA@@U1@@LT_Namespace@@$$FYAXPEAU_PAINTCALLBACKDATA@@PEBU1@_K@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x001D3258 File Offset: 0x001D1458
	public static method __m2mep@??$L_SetMemory@X@LT_Namespace@@$$FYAXPEAXH_K@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x00126700 File Offset: 0x00124D00
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@MMOLHDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC@;

	// Token: 0x040001B6 RID: 438 RVA: 0x00126758 File Offset: 0x00124D58
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040001B7 RID: 439 RVA: 0x00126798 File Offset: 0x00124D98
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@ENCJKBKJ@L_ClrConvert?$AA@;

	// Token: 0x040001B8 RID: 440 RVA: 0x001267B0 File Offset: 0x00124DB0
	internal static $ArrayType$$$BY0CH@$$CB_W ??_C@_1EO@HEJPMML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAs?$AAp?$AAl?$AAa?$AAy?$AAC?$AAm@;

	// Token: 0x040001B9 RID: 441 RVA: 0x001F08F0 File Offset: 0x001EEAF0
	internal static int _nModuleLock;

	// Token: 0x040001BA RID: 442 RVA: 0x001D3248 File Offset: 0x001D1448
	public static method __m2mep@?ManagedLoadLTCLR@?A0xcc0e6ed0@@$$FYAHXZ;

	// Token: 0x040001BB RID: 443 RVA: 0x001D3238 File Offset: 0x001D1438
	public static method __m2mep@?ManagedUnloadLTCLR@?A0xcc0e6ed0@@$$FYAXXZ;

	// Token: 0x040001BC RID: 444 RVA: 0x001D3228 File Offset: 0x001D1428
	public static method __m2mep@?CallClrConvert@?A0xcc0e6ed0@@$$FYAHPEAXPEAE1HHHH@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x001E2C10 File Offset: 0x001E0E10
	internal static _DISTHREADDATA g_DisThreadData;

	// Token: 0x040001BE RID: 446 RVA: 0x001D194C File Offset: 0x001CFB4C
	internal static uint g_dwDisTlsIndex;

	// Token: 0x040001BF RID: 447 RVA: 0x00126800 File Offset: 0x00124E00
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@LIHFICBH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAs?$AAU?$AAt?$AAi?$AAl?$AA?4?$AAc@;

	// Token: 0x040001C0 RID: 448 RVA: 0x001253C0 File Offset: 0x001239C0
	internal static $ArrayType$$$BY0BAA@$$CBI g_SquareTable;

	// Token: 0x040001C1 RID: 449 RVA: 0x001D3218 File Offset: 0x001D1418
	public static method __m2mep@??$L_SetMemory@U_BITMAPINFO3@@@LT_Namespace@@$$FYAXPEAU_BITMAPINFO3@@H_K@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x00126850 File Offset: 0x00124E50
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@GHMPBIPL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAo?$AAu?$AAb?$AAl?$AAe?$AAB?$AAu?$AAf@;

	// Token: 0x040001C3 RID: 451 RVA: 0x001268A0 File Offset: 0x00124EA0
	internal static $ArrayType$$$BY0M@$$CB_W ??_C@_1BI@NIDMGJPB@?$AAL?$AAE?$AAA?$AAD?$AAM?$AAA?$AAG?$AAD?$AAA?$AAT?$AAA?$AA?$AA@;

	// Token: 0x040001C4 RID: 452 RVA: 0x001268C0 File Offset: 0x00124EC0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@JDAOMJPF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAa?$AAg?$AAG?$AAl?$AAa?$AAs?$AAs?$AA?4@;

	// Token: 0x040001C5 RID: 453 RVA: 0x001253B8 File Offset: 0x001239B8
	internal static $ArrayType$$$BY07$$CBE Bits;

	// Token: 0x040001C6 RID: 454 RVA: 0x001D3208 File Offset: 0x001D1408
	public static method __m2mep@??$L_CopyMemory@U_MAGGLASSPAINTOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_MAGGLASSPAINTOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x00126910 File Offset: 0x00124F10
	internal static $ArrayType$$$BY0CF@$$CB_W ??_C@_1EK@FBIMCIDC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAa?$AAg?$AAi?$AAc?$AAW?$AAa?$AAn?$AAd@;

	// Token: 0x040001C8 RID: 456 RVA: 0x001253B0 File Offset: 0x001239B0
	internal static $ArrayType$$$BY07$$CBE LTDIS_MASKVAL;

	// Token: 0x040001C9 RID: 457 RVA: 0x001D31F8 File Offset: 0x001D13F8
	public static method __m2mep@??$L_SetMemory@U_MAGICWANDDATA@@@LT_Namespace@@$$FYAXPEAU_MAGICWANDDATA@@H_K@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x001D31E8 File Offset: 0x001D13E8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xf239fd05@@$$J0YAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x00126960 File Offset: 0x00124F60
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@BLILFPAD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAF?$AAi?$AAl?$AAe?$AA?4@;

	// Token: 0x040001CC RID: 460 RVA: 0x001269A8 File Offset: 0x00124FA8
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@MOGLPDLB@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?5?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AA?5?$AAv?$AA1?$AA?4?$AA0?$AA?$AA?$AA?$AA@;

	// Token: 0x040001CD RID: 461 RVA: 0x001D31D8 File Offset: 0x001D13D8
	public static method __m2mep@??$L_SetMemory@U_METABITMAP@@@LT_Namespace@@$$FYAXPEAU_METABITMAP@@H_K@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x001269E0 File Offset: 0x00124FE0
	internal static $ArrayType$$$BY0CF@$$CB_W ??_C@_1EK@LMBOBBEO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAa?$AAi?$AAn?$AAt?$AAU?$AAt?$AAi?$AAl@;

	// Token: 0x040001CF RID: 463 RVA: 0x00126A30 File Offset: 0x00125030
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@HPGKBHJA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAl?$AAa?$AAy?$AAb?$AAa?$AAc?$AAk?$AA?4@;

	// Token: 0x040001D0 RID: 464 RVA: 0x001D31C8 File Offset: 0x001D13C8
	public static method __m2mep@??$L_CompareMemory@UtagRGBQUAD@@U1@@LT_Namespace@@$$FYAHPEBUtagRGBQUAD@@0_K@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x00126C84 File Offset: 0x00125284
	internal static $ArrayType$$$BY00$$CB_W ??_C@_11LOCGONAA@?$AA?$AA@;

	// Token: 0x040001D2 RID: 466 RVA: 0x00126A78 File Offset: 0x00125078
	internal static $ArrayType$$$BY06$$CB_W ??_C@_1O@LNKPKJJI@?$AAd?$AAe?$AAv?$AAi?$AAc?$AAe?$AA?$AA@;

	// Token: 0x040001D3 RID: 467 RVA: 0x00126A88 File Offset: 0x00125088
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@GMFJBEKP@?$AAw?$AAi?$AAn?$AAd?$AAo?$AAw?$AAs?$AA?$AA@;

	// Token: 0x040001D4 RID: 468 RVA: 0x00126AA0 File Offset: 0x001250A0
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@DILMJLEL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAr?$AAi?$AAn?$AAt?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x040001D5 RID: 469 RVA: 0x00126AE8 File Offset: 0x001250E8
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@ICAACBHO@?$AAL?$AAE?$AAA?$AAD?$AA?5?$AAG?$AAR?$AAA?$AAP?$AAH?$AAI?$AAC?$AA?$AA@;

	// Token: 0x040001D6 RID: 470 RVA: 0x001D31B8 File Offset: 0x001D13B8
	public static method __m2mep@??$L_SetMemory@U_DOCINFOW@@@LT_Namespace@@$$FYAXPEAU_DOCINFOW@@H_K@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x001D31A8 File Offset: 0x001D13A8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xaeba3d73@@$$J0YAHXZ;

	// Token: 0x040001D8 RID: 472 RVA: 0x00126B10 File Offset: 0x00125110
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@FEPAGAEB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAe?$AAg?$AAi?$AAo?$AAn?$AA?4?$AAc?$AAp@;

	// Token: 0x040001D9 RID: 473 RVA: 0x00126B78 File Offset: 0x00125178
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@PICGEGJB@?$AAD?$AAI?$AAS?$AAP?$AAL?$AAA?$AAY?$AA?$AA@;

	// Token: 0x040001DA RID: 474 RVA: 0x00126B88 File Offset: 0x00125188
	internal static $ArrayType$$$BY07$$CBG ?MainHatchBits@?2??MyFrameRgn@@YAXPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@IH@Z@4QBGB;

	// Token: 0x040001DB RID: 475 RVA: 0x00126B58 File Offset: 0x00125158
	internal static $ArrayType$$$BY0BA@$$CBG ?aBrushBitmap@?1??CreateFrameBrushes@@YAHXZ@4QBGB;

	// Token: 0x040001DC RID: 476 RVA: 0x001E35B0 File Offset: 0x001E17B0
	internal static $ArrayType$$$BY07PEAUHBRUSH__@@ hFrameBrush;

	// Token: 0x040001DD RID: 477 RVA: 0x001D3198 File Offset: 0x001D1398
	public static method __m2mep@??$L_CopyMemory@IH@LT_Namespace@@$$FYAXPEAIPEBH_K@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x001D3188 File Offset: 0x001D1388
	public static method __m2mep@??$L_SetMemory@U_DEFRGNSTRUCT@@@LT_Namespace@@$$FYAXPEAU_DEFRGNSTRUCT@@H_K@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x001D3178 File Offset: 0x001D1378
	public static method __m2mep@??$L_CopyMemory@U_RGNDATA@@U1@@LT_Namespace@@$$FYAXPEAU_RGNDATA@@PEBU1@_K@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x001D3168 File Offset: 0x001D1368
	public static method __m2mep@??$L_CopyMemory@UtagRECT@@U1@@LT_Namespace@@$$FYAXPEAUtagRECT@@PEBU1@_K@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x001D3158 File Offset: 0x001D1358
	public static method __m2mep@??$L_MoveMemory@II@LT_Namespace@@$$FYAXPEAIPEBI_K@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x001D3148 File Offset: 0x001D1348
	public static method __m2mep@??$L_CompareMemory@HH@LT_Namespace@@$$FYAHPEBH0_K@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x001D3138 File Offset: 0x001D1338
	public static method __m2mep@??$L_CopyMemory@EU_RGNDATA@@@LT_Namespace@@$$FYAXPEAEPEBU_RGNDATA@@_K@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x001D3128 File Offset: 0x001D1328
	public static method __m2mep@??$L_SetMemory@U_RGNDATA@@@LT_Namespace@@$$FYAXPEAU_RGNDATA@@H_K@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x001D3118 File Offset: 0x001D1318
	public static method __m2mep@??$L_SetMemory@U_LEADRGN@@@LT_Namespace@@$$FYAXPEAU_LEADRGN@@H_K@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x001D3108 File Offset: 0x001D1308
	public static method __m2mep@??$L_SetMemory@UtagRECT@@@LT_Namespace@@$$FYAXPEAUtagRECT@@H_K@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x001D30F8 File Offset: 0x001D12F8
	public static method __m2mep@??$L_SetMemory@H@LT_Namespace@@$$FYAXPEAHH_K@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x001D30E8 File Offset: 0x001D12E8
	public static method __m2mep@??$L_CopyMemory@HH@LT_Namespace@@$$FYAXPEAHPEBH_K@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x00126BA0 File Offset: 0x001251A0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@NACDEBML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAg?$AAn?$AAC?$AAo?$AAl?$AAo?$AAr?$AA?4@;

	// Token: 0x040001EA RID: 490 RVA: 0x00126BF0 File Offset: 0x001251F0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@DFAFCDFH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAd?$AAi?$AAs?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAU?$AAn?$AAd?$AAe?$AAr?$AAl?$AAa?$AAy?$AA?4@;

	// Token: 0x040001EB RID: 491 RVA: 0x00126C40 File Offset: 0x00125240
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@LNFDOAMO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAA?$AAl?$AAl?$AAo?$AAc?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x040001EC RID: 492 RVA: 0x00126C84 File Offset: 0x00125284
	internal static $ArrayType$$$BY01$$CBD ??_C@_01LOCGONAA@?$AA?$AA@;

	// Token: 0x040001ED RID: 493 RVA: 0x00126C88 File Offset: 0x00125288
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@DPPJEOD@?$AAp?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AA?9?$AA?$DO?$AAn?$AAL?$AAo?$AAc?$AAk?$AAC?$AAo?$AAu?$AAn?$AAt?$AA?5?$AA?$DN?$AA?5?$AA?$CF?$AAd?$AA?6?$AA?$AA@;

	// Token: 0x040001EE RID: 494 RVA: 0x00126CC0 File Offset: 0x001252C0
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@FBAKLPPD@?$AAL?$AA_?$AAA?$AAc?$AAc?$AAe?$AAs?$AAs?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AA?$AA@;

	// Token: 0x040001EF RID: 495 RVA: 0x00126CE0 File Offset: 0x001252E0
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@FOIBHCKP@?$AAL?$AA_?$AAR?$AAe?$AAl?$AAe?$AAa?$AAs?$AAe?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AA?$AA@;

	// Token: 0x040001F0 RID: 496 RVA: 0x00126D00 File Offset: 0x00125300
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@KFLLDHDG@?$AAL?$AA_?$AAF?$AAr?$AAe?$AAe?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AA?$AA@;

	// Token: 0x040001F1 RID: 497 RVA: 0x001F11E0 File Offset: 0x001EF3E0
	internal static int ?lastday@?ED@??IntAllocateBitmap@?A0x48586df3@@YAHPEAU_BITMAPHANDLE@@IPEAUtagRGBQUAD@@@Z@4HA;

	// Token: 0x040001F2 RID: 498 RVA: 0x001F11DC File Offset: 0x001EF3DC
	internal static int ?lastmonth@?ED@??IntAllocateBitmap@?A0x48586df3@@YAHPEAU_BITMAPHANDLE@@IPEAUtagRGBQUAD@@@Z@4HA;

	// Token: 0x040001F3 RID: 499 RVA: 0x001F11D8 File Offset: 0x001EF3D8
	internal static int ?lastyear@?ED@??IntAllocateBitmap@?A0x48586df3@@YAHPEAU_BITMAPHANDLE@@IPEAUtagRGBQUAD@@@Z@4HA;

	// Token: 0x040001F4 RID: 500 RVA: 0x001F0900 File Offset: 0x001EEB00
	internal unsafe static void* g_AllocateBitmapCallbackUserData;

	// Token: 0x040001F5 RID: 501 RVA: 0x001F08F8 File Offset: 0x001EEAF8
	internal static method g_AllocateBitmapCallback;

	// Token: 0x040001F6 RID: 502 RVA: 0x001F11D4 File Offset: 0x001EF3D4
	internal static int ?lastday@?DK@??L_InitBitmapWithCallbacks@@YAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z@4HA;

	// Token: 0x040001F7 RID: 503 RVA: 0x001F11D0 File Offset: 0x001EF3D0
	internal static int ?lastmonth@?DK@??L_InitBitmapWithCallbacks@@YAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z@4HA;

	// Token: 0x040001F8 RID: 504 RVA: 0x001F11CC File Offset: 0x001EF3CC
	internal static int ?lastyear@?DK@??L_InitBitmapWithCallbacks@@YAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z@4HA;

	// Token: 0x040001F9 RID: 505 RVA: 0x00125380 File Offset: 0x00123980
	internal static $ArrayType$$$BY0BI@$$CB_W _szCompanyName;

	// Token: 0x040001FA RID: 506 RVA: 0x00125280 File Offset: 0x00123880
	internal static $ArrayType$$$BY0BAA@$$CBE aLUT;

	// Token: 0x040001FB RID: 507 RVA: 0x001D30D8 File Offset: 0x001D12D8
	public static method __m2mep@??$L_CopyMemory@XX@LT_Namespace@@$$FYAXPEAXPEBX_K@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x001D30C8 File Offset: 0x001D12C8
	public static method __m2mep@??$L_SetMemory@U_ROWPTR@@@LT_Namespace@@$$FYAXPEAU_ROWPTR@@H_K@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x001D30B8 File Offset: 0x001D12B8
	public static method __m2mep@??$L_CopyMemory@U_BITMAPHANDLE@@U1@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@PEBU1@_K@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x001D30A8 File Offset: 0x001D12A8
	public static method __m2mep@??$L_CopyMemory@U_BITMAPHANDLEDATACALLBACKS@@U1@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLEDATACALLBACKS@@PEBU1@_K@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x001D3098 File Offset: 0x001D1298
	public static method __m2mep@??$L_SetMemory@U_BITMAPHANDLEDATACALLBACKS@@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLEDATACALLBACKS@@H_K@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x001D3088 File Offset: 0x001D1288
	public static method __m2mep@?LongToPtr@@$$J0YAPEAXJ@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x001D3078 File Offset: 0x001D1278
	public static method __m2mep@?PtrToLong@@$$J0YAJPEBX@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x001D3068 File Offset: 0x001D1268
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x48586df3@@$$J0YAHXZ;

	// Token: 0x04000203 RID: 515 RVA: 0x00126D20 File Offset: 0x00125320
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@HFKADJMH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAA?$AAl?$AAp?$AAh?$AAa?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x04000204 RID: 516 RVA: 0x001D1958 File Offset: 0x001CFB58
	internal static $ArrayType$$$BY07E MaskBit;

	// Token: 0x04000205 RID: 517 RVA: 0x001D3058 File Offset: 0x001D1258
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xeb23d612@@$$J0YAHXZ;

	// Token: 0x04000206 RID: 518 RVA: 0x00126DB0 File Offset: 0x001253B0
	internal static $ArrayType$$$BY0BN@$$CB_W ??_C@_1DK@PEPPKJJM@?$AA?$HM?$AAt?$AAs?$AAw?$AA?$GA?$AAz?$AAy?$AA?$HL?$AAk?$AA?$BJ?$AA?$AB?$AA?$AI?$AA?$BC?$AA?$HP?$AA?$FN?$AAV?$AAS?$AAY?$AAK?$AA?2?$AA?$BA?$AA?$HP?$AA?$FN?$AAG?$AA?$FN?$AAV?$AAS?$AA7?$AA?$AA@;

	// Token: 0x04000207 RID: 519 RVA: 0x00126DF0 File Offset: 0x001253F0
	internal static $ArrayType$$$BY0BKK@$$CB_W ??_C@_1DFE@JCACNGCD@?$AAd?$AAY?$AA?$FL?$AA?$EA?$AA?$BE?$AAT?$AAF?$AAG?$AAT?$AAP?$AAS?$AAP?$AAF?$AAZ?$AA?$FL?$AA?$FL?$AA?$BG?$AA_?$AAY?$AAJ?$AA?$BA?$AAS?$AAW?$AAV?$AAZ?$AA?$BF?$AAR?$AAR?$AAN?$AA?2?$AA?2?$AA?$FO@;

	// Token: 0x04000208 RID: 520 RVA: 0x00127148 File Offset: 0x00125748
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@OHANOKKC@?$AA?$CF?$AA0?$AA2?$AAd?$AA?1?$AA?$CF?$AA0?$AA2?$AAd?$AA?1?$AA?$CF?$AA0?$AA4?$AAd?$AA?$AA@;

	// Token: 0x04000209 RID: 521 RVA: 0x00127168 File Offset: 0x00125768
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@MFCIMBB@?$AAM?$AAS?$AA?5?$AAS?$AAa?$AAn?$AAs?$AA?5?$AAS?$AAe?$AAr?$AAi?$AAf?$AA?$AA@;

	// Token: 0x0400020A RID: 522 RVA: 0x00127188 File Offset: 0x00125788
	internal static $ArrayType$$$BY0L@$$CB_W ??_C@_1BG@DAKEIPLC@?$AAx?$AAx?$AA?1?$AAx?$AAx?$AA?1?$AAx?$AAx?$AAx?$AAx?$AA?$AA@;

	// Token: 0x0400020B RID: 523 RVA: 0x001271A0 File Offset: 0x001257A0
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@FNLBIDJN@?$AAE?$AAx?$AAp?$AAi?$AAr?$AAa?$AAt?$AAi?$AAo?$AAn?$AA?5?$AAD?$AAa?$AAt?$AAe?$AA?5?$AA?$DN?$AA?$AA@;

	// Token: 0x0400020C RID: 524 RVA: 0x001271D0 File Offset: 0x001257D0
	internal static $ArrayType$$$BY0BEP@$$CB_W ??_C@_1CJO@CCMDIFNN@?$AAd?$AAY?$AA?$FL?$AA?$EA?$AA?$BE?$AAQ?$AAS?$AAZ?$AAW?$AA?$BJ?$AAG?$AAP?$AAA?$AA?$BD?$AAW?$AAZ?$AA?$FL?$AAG?$AAQ?$AAU?$AAU?$AAU?$AA?$BC?$AAD?$AA?$FN?$AAA?$AA?$FO?$AA?$BH?$AAY?$AAW?$AA?$BA?$AAT@;

	// Token: 0x0400020D RID: 525 RVA: 0x00127470 File Offset: 0x00125A70
	internal static $ArrayType$$$BY0JF@$$CB_W ??_C@_1BCK@JBNLFLEA@?$AAd?$AAY?$AA?$FL?$AA?$EA?$AA?$BE?$AAY?$AA_?$AAU?$AAJ?$AAX?$AAB?$AAH?$AA?$BC?$AA?$FL?$AAU?$AAF?$AA?$BG?$AAR?$AA?$EA?$AAI?$AAY?$AAC?$AAW?$AAW?$AA?$BK?$AA?$DP?$AAu?$AAX?$AAV?$AAM?$AAQ?$AAR@;

	// Token: 0x0400020E RID: 526 RVA: 0x001275A0 File Offset: 0x00125BA0
	internal static $ArrayType$$$BY0DF@$$CB_W ??_C@_1GK@JLAHLCOE@?$AAh?$AAt?$AAt?$AAp?$AA?3?$AA?1?$AA?1?$AAw?$AAw?$AAw?$AA?4?$AAl?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAo?$AAm?$AA?1?$AAh?$AAo?$AAm?$AAe?$AA2?$AA?1?$AAg@;

	// Token: 0x0400020F RID: 527 RVA: 0x00127610 File Offset: 0x00125C10
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19BDAJEHDN@?$AAo?$AAp?$AAe?$AAn?$AA?$AA@;

	// Token: 0x04000210 RID: 528 RVA: 0x00127620 File Offset: 0x00125C20
	internal static $ArrayType$$$BY0L@$$CBD ??_C@_0L@JBDAIMCA@?$CFd?1?$CFd?1?$CFd?$AN?6?$AA@;

	// Token: 0x04000211 RID: 529 RVA: 0x00127630 File Offset: 0x00125C30
	internal static $ArrayType$$$BY0BP@$$CBD ??_C@_0BP@LHDLDNFK@L_INTGETEXPIREDATE?3?5?$CFd?1?$CFd?1?$CFd?$AN?6?$AA@;

	// Token: 0x04000212 RID: 530 RVA: 0x001F1224 File Offset: 0x001EF424
	internal static int ?lastday@?N@??ISEXPIRED@@YAHH@Z@4HA;

	// Token: 0x04000213 RID: 531 RVA: 0x001F1220 File Offset: 0x001EF420
	internal static int ?lastmonth@?N@??ISEXPIRED@@YAHH@Z@4HA;

	// Token: 0x04000214 RID: 532 RVA: 0x001F121C File Offset: 0x001EF41C
	internal static int ?lastyear@?N@??ISEXPIRED@@YAHH@Z@4HA;

	// Token: 0x04000215 RID: 533 RVA: 0x001F1218 File Offset: 0x001EF418
	internal static int ?bInLabel@?1??MyDialogProc@?A0xb7cfdb71@@YA_JPEAUHWND__@@I_K_J@Z@4HA;

	// Token: 0x04000216 RID: 534 RVA: 0x001F1210 File Offset: 0x001EF410
	internal unsafe static void* ?hIcon@?1??MyDialogProc@?A0xb7cfdb71@@YA_JPEAUHWND__@@I_K_J@Z@4PEAXEA;

	// Token: 0x04000217 RID: 535 RVA: 0x001F1208 File Offset: 0x001EF408
	internal unsafe static HFONT__* ?hUnderlineFont@?1??MyDialogProc@?A0xb7cfdb71@@YA_JPEAUHWND__@@I_K_J@Z@4PEAUHFONT__@@EA;

	// Token: 0x04000218 RID: 536 RVA: 0x001F1200 File Offset: 0x001EF400
	internal unsafe static HICON__* ?hHandCursor@?1??MyDialogProc@?A0xb7cfdb71@@YA_JPEAUHWND__@@I_K_J@Z@4PEAUHICON__@@EA;

	// Token: 0x04000219 RID: 537 RVA: 0x001F11F8 File Offset: 0x001EF3F8
	internal unsafe static HICON__* ?hArrowCursor@?1??MyDialogProc@?A0xb7cfdb71@@YA_JPEAUHWND__@@I_K_J@Z@4PEAUHICON__@@EA;

	// Token: 0x0400021A RID: 538 RVA: 0x001F11A0 File Offset: 0x001EF3A0
	internal static method pfnCreateDialogIndirect;

	// Token: 0x0400021B RID: 539 RVA: 0x001171B8 File Offset: 0x001157B8
	internal static method pfnCreateDialogIndirect$initializer$;

	// Token: 0x0400021C RID: 540 RVA: 0x00126D88 File Offset: 0x00125388
	internal static $ArrayType$$$BY0BB@$$CB_W ?szAfxOldWndProc6@?1??UnsubclassMFC@?A0xb7cfdb71@@YAXPEAUHWND__@@@Z@4QB_WB;

	// Token: 0x0400021D RID: 541 RVA: 0x00126D68 File Offset: 0x00125368
	internal static $ArrayType$$$BY0O@$$CB_W ?szAfxOldWndProc5@?1??UnsubclassMFC@?A0xb7cfdb71@@YAXPEAUHWND__@@@Z@4QB_WB;

	// Token: 0x0400021E RID: 542 RVA: 0x001F11E4 File Offset: 0x001EF3E4
	internal static int ?nCount@?1??ModalDialogProc@@YA_JPEAUHWND__@@I_K_J@Z@4HA;

	// Token: 0x0400021F RID: 543 RVA: 0x001F11E8 File Offset: 0x001EF3E8
	internal static uint ?uIDTimer@?1??ModalDialogProc@@YA_JPEAUHWND__@@I_K_J@Z@4IA;

	// Token: 0x04000220 RID: 544 RVA: 0x001F11F0 File Offset: 0x001EF3F0
	internal unsafe static void* ?hIcon@?1??ModalDialogProc@@YA_JPEAUHWND__@@I_K_J@Z@4PEAXEA;

	// Token: 0x04000221 RID: 545 RVA: 0x001E36C0 File Offset: 0x001E18C0
	internal unsafe static void* g_hNagWindowThread;

	// Token: 0x04000222 RID: 546 RVA: 0x001F0928 File Offset: 0x001EEB28
	internal unsafe static void* g_hNagWindowKilledEvent;

	// Token: 0x04000223 RID: 547 RVA: 0x001F0920 File Offset: 0x001EEB20
	internal unsafe static void* g_hKillNagWindowEvent;

	// Token: 0x04000224 RID: 548 RVA: 0x001F08F4 File Offset: 0x001EEAF4
	internal static uint g_nThreadID;

	// Token: 0x04000225 RID: 549 RVA: 0x001F0918 File Offset: 0x001EEB18
	internal static ulong g_nTimerID;

	// Token: 0x04000226 RID: 550 RVA: 0x001F0910 File Offset: 0x001EEB10
	internal unsafe static HINSTANCE__* g_hInstance;

	// Token: 0x04000227 RID: 551 RVA: 0x001F0908 File Offset: 0x001EEB08
	internal unsafe static HINSTANCE__* g_hInstanceLEAD;

	// Token: 0x04000228 RID: 552 RVA: 0x001D3048 File Offset: 0x001D1248
	public static method __m2mep@??$L_CopyMemory@F_W@LT_Namespace@@$$FYAXPEAFPEB_W_K@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x001D3038 File Offset: 0x001D1238
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xb7cfdb71@@$$J0YAHXZ;

	// Token: 0x0400022A RID: 554 RVA: 0x001D3028 File Offset: 0x001D1228
	public static method __m2mep@?HandleToLong@@$$J0YAJPEBX@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x001D3018 File Offset: 0x001D1218
	public static method __m2mep@?wcsstr@@$$FYAPEA_WPEA_WPEB_W@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x001D3008 File Offset: 0x001D1208
	public static method __m2mep@?PtrToUlong@@$$J0YAKPEBX@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x001D2FF8 File Offset: 0x001D11F8
	public static method __m2mep@?SendMessage@@$$J0YA_JPEAUHWND__@@I_K_J@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x00127650 File Offset: 0x00125C50
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@BIPGDCKH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAu?$AAn@;

	// Token: 0x0400022F RID: 559 RVA: 0x001D2FE8 File Offset: 0x001D11E8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xd57dd22e@@$$J0YAHXZ;

	// Token: 0x04000230 RID: 560 RVA: 0x001276A0 File Offset: 0x00125CA0
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@IKDCKPO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAa?$AAt?$AAc@;

	// Token: 0x04000231 RID: 561 RVA: 0x001D2FD8 File Offset: 0x001D11D8
	public static method __m2mep@??$L_SetMemory@_J@LT_Namespace@@$$FYAXPEA_JH_K@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x001276F0 File Offset: 0x00125CF0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@PFBBDIMD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAs?$AA?4@;

	// Token: 0x04000233 RID: 563 RVA: 0x001D2FC8 File Offset: 0x001D11C8
	public static method __m2mep@??$NewSingle@VCColorMatch@@@LT_Namespace@@$$FYAPEAVCColorMatch@@HPEA_WPEAV1@@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x001D2FB8 File Offset: 0x001D11B8
	public static method __m2mep@??$DeleteSingle@VCColorMatch@@@LT_Namespace@@$$FYAXHPEA_WPEAVCColorMatch@@@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x001D2FA8 File Offset: 0x001D11A8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x5310fe6b@@$$J0YAHXZ;

	// Token: 0x04000236 RID: 566 RVA: 0x00127740 File Offset: 0x00125D40
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@CHKNIIC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAb?$AAi?$AAn?$AAe?$AA?4?$AAc@;

	// Token: 0x04000237 RID: 567 RVA: 0x00125278 File Offset: 0x00123878
	internal static $ArrayType$$$BY07$$CBE cRightMask_7;

	// Token: 0x04000238 RID: 568 RVA: 0x00125270 File Offset: 0x00123870
	internal static $ArrayType$$$BY07$$CBE cLeftMask_7;

	// Token: 0x04000239 RID: 569 RVA: 0x0012526C File Offset: 0x0012386C
	internal static $ArrayType$$$BY03$$CBE cRightMask_6;

	// Token: 0x0400023A RID: 570 RVA: 0x00125268 File Offset: 0x00123868
	internal static $ArrayType$$$BY03$$CBE cLeftMask_6;

	// Token: 0x0400023B RID: 571 RVA: 0x00125260 File Offset: 0x00123860
	internal static $ArrayType$$$BY07$$CBE cRightMask_5;

	// Token: 0x0400023C RID: 572 RVA: 0x001D1950 File Offset: 0x001CFB50
	internal static $ArrayType$$$BY07E cLeftMask_5;

	// Token: 0x0400023D RID: 573 RVA: 0x00125258 File Offset: 0x00123858
	internal static $ArrayType$$$BY01$$CBE cRightMask_4;

	// Token: 0x0400023E RID: 574 RVA: 0x00125214 File Offset: 0x00123814
	internal static $ArrayType$$$BY01$$CBE cLeftMask_4;

	// Token: 0x0400023F RID: 575 RVA: 0x00125250 File Offset: 0x00123850
	internal static $ArrayType$$$BY07$$CBE cRightMask_3;

	// Token: 0x04000240 RID: 576 RVA: 0x00125248 File Offset: 0x00123848
	internal static $ArrayType$$$BY07$$CBE cLeftMask_3;

	// Token: 0x04000241 RID: 577 RVA: 0x001D1948 File Offset: 0x001CFB48
	internal static $ArrayType$$$BY03E cRightMask_2;

	// Token: 0x04000242 RID: 578 RVA: 0x00124384 File Offset: 0x00122984
	internal static $ArrayType$$$BY03$$CBE cLeftMask_2;

	// Token: 0x04000243 RID: 579 RVA: 0x00125240 File Offset: 0x00123840
	internal static $ArrayType$$$BY07$$CBE cRightMask_1;

	// Token: 0x04000244 RID: 580 RVA: 0x00125238 File Offset: 0x00123838
	internal static $ArrayType$$$BY07$$CBE cLeftMask_1;

	// Token: 0x04000245 RID: 581 RVA: 0x001D2F98 File Offset: 0x001D1198
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xacd0db44@@$$J0YAHXZ;

	// Token: 0x04000246 RID: 582 RVA: 0x00127790 File Offset: 0x00125D90
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@OMGMLEMB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAp?$AAy?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000247 RID: 583 RVA: 0x001D2F88 File Offset: 0x001D1188
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xcfacc064@@$$J0YAHXZ;

	// Token: 0x04000248 RID: 584 RVA: 0x001277D0 File Offset: 0x00125DD0
	internal static $ArrayType$$$BY0CH@$$CB_W ??_C@_1EO@JBAHPAOH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAr?$AAe?$AAa?$AAt?$AAe?$AAG?$AAS?$AAc@;

	// Token: 0x04000249 RID: 585 RVA: 0x001D2F78 File Offset: 0x001D1178
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x18052904@@$$J0YAHXZ;

	// Token: 0x0400024A RID: 586 RVA: 0x001D2F68 File Offset: 0x001D1168
	public static method __m2mep@??$L_CompareMemory@EE@LT_Namespace@@$$FYAHPEBE0_K@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x00127820 File Offset: 0x00125E20
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@OACLHGCH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAb?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x0400024C RID: 588 RVA: 0x001D2F58 File Offset: 0x001D1158
	public static method __m2mep@??$L_MoveMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x001D2F48 File Offset: 0x001D1148
	public static method __m2mep@??$L_SetMemory@UtagICEXYZTRIPLE@@@LT_Namespace@@$$FYAXPEAUtagICEXYZTRIPLE@@H_K@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x001D2F38 File Offset: 0x001D1138
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xeb71ad3c@@$$J0YAHXZ;

	// Token: 0x0400024F RID: 591 RVA: 0x00127860 File Offset: 0x00125E60
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@HBBIAJBH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAs?$AAp?$AAa?$AAt?$AAc?$AAh?$AA?4@;

	// Token: 0x04000250 RID: 592 RVA: 0x001E37E0 File Offset: 0x001E19E0
	internal static _DISDISPATCH g_ltdis;

	// Token: 0x04000251 RID: 593 RVA: 0x001F0930 File Offset: 0x001EEB30
	internal static int g_bDisDispatchInit;

	// Token: 0x04000252 RID: 594 RVA: 0x001D2F28 File Offset: 0x001D1128
	public static method __m2mep@??$L_SetMemory@U_DISDISPATCH@@@LT_Namespace@@$$FYAXPEAU_DISDISPATCH@@H_K@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x001D2F18 File Offset: 0x001D1118
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x731607ea@@$$J0YAHXZ;

	// Token: 0x04000254 RID: 596 RVA: 0x001278B0 File Offset: 0x00125EB0
	internal static $ArrayType$$$BY0CF@$$CB_W ??_C@_1EK@LLLOJHGK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAl?$AAl?$AAL?$AAo?$AAa?$AAd?$AAe?$AAr@;

	// Token: 0x04000255 RID: 597 RVA: 0x00127900 File Offset: 0x00125F00
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@IDPLILGP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAF?$AAi?$AAl?$AAl?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000256 RID: 598 RVA: 0x001D2F08 File Offset: 0x001D1108
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xb031e93e@@$$J0YAHXZ;

	// Token: 0x04000257 RID: 599 RVA: 0x00127940 File Offset: 0x00125F40
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@HEBDJIGJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAF?$AAl?$AAi?$AAp?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000258 RID: 600 RVA: 0x001D2EF8 File Offset: 0x001D10F8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xdefd0a1d@@$$J0YAHXZ;

	// Token: 0x04000259 RID: 601 RVA: 0x00127980 File Offset: 0x00125F80
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@IGKLNGOD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAS?$AAc?$AAa?$AAl?$AA?4@;

	// Token: 0x0400025A RID: 602 RVA: 0x001D2EE8 File Offset: 0x001D10E8
	public static method __m2mep@??$L_SetMemory@G@LT_Namespace@@$$FYAXPEAGH_K@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x001D2ED8 File Offset: 0x001D10D8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x419f75ec@@$$J0YAHXZ;

	// Token: 0x0400025C RID: 604 RVA: 0x001279D0 File Offset: 0x00125FD0
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@HLHHLEML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAH?$AAu?$AAg?$AAe?$AAM?$AAe?$AAm?$AAo?$AAr@;

	// Token: 0x0400025D RID: 605 RVA: 0x00127A20 File Offset: 0x00126020
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@KCFPADML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAe?$AAa?$AAd?$AAD?$AAc?$AA?4?$AAc?$AAp@;

	// Token: 0x0400025E RID: 606 RVA: 0x001D2EC8 File Offset: 0x001D10C8
	public static method __m2mep@?ULongToHandle@@$$J0YAPEAXK@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x001D2EB8 File Offset: 0x001D10B8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x6ad55d93@@$$J0YAHXZ;

	// Token: 0x04000260 RID: 608 RVA: 0x00127A70 File Offset: 0x00126070
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@KLEMFNHI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAi?$AAs?$AAt?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000261 RID: 609 RVA: 0x001D2EA8 File Offset: 0x001D10A8
	public static method __m2mep@??$L_MoveMemory@U_BITMAPHANDLE@@U1@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@PEBU1@_K@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x00128198 File Offset: 0x00126798
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@EKAAEICG@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAD?$AAO?$AAC?$AAU?$AAM?$AAE?$AAN?$AAT?$AA?$AA@;

	// Token: 0x04000263 RID: 611 RVA: 0x00128168 File Offset: 0x00126768
	internal static $ArrayType$$$BY0BG@$$CB_W ??_C@_1CM@MEDNCCPB@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAB?$AAA?$AAR?$AAC?$AAO?$AAD?$AAE?$AAS?$AA_?$AA1?$AAD?$AA?$AA@;

	// Token: 0x04000264 RID: 612 RVA: 0x00128138 File Offset: 0x00126738
	internal static $ArrayType$$$BY0BG@$$CB_W ??_C@_1CM@ECKJFAFP@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAB?$AAA?$AAR?$AAC?$AAO?$AAD?$AAE?$AAS?$AA_?$AA2?$AAD?$AA?$AA@;

	// Token: 0x04000265 RID: 613 RVA: 0x00128100 File Offset: 0x00126700
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@GOLACKKB@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAR?$AAA?$AAS?$AAT?$AAE?$AAR?$AA_?$AAP?$AAD?$AAF?$AA_?$AAR?$AAE?$AAA?$AAD?$AA?$AA@;

	// Token: 0x04000266 RID: 614 RVA: 0x001280C8 File Offset: 0x001266C8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@KDFHBKCD@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAR?$AAA?$AAS?$AAT?$AAE?$AAR?$AA_?$AAP?$AAD?$AAF?$AA_?$AAS?$AAA?$AAV?$AAE?$AA?$AA@;

	// Token: 0x04000267 RID: 615 RVA: 0x00128098 File Offset: 0x00126698
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@FDLEOJGM@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAP?$AAD?$AAF?$AA_?$AAA?$AAD?$AAV?$AAA?$AAN?$AAC?$AAE?$AAD?$AA?$AA@;

	// Token: 0x04000268 RID: 616 RVA: 0x00128078 File Offset: 0x00126678
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@ICFKAECB@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAJ?$AAB?$AAI?$AAG?$AA2?$AA?$AA@;

	// Token: 0x04000269 RID: 617 RVA: 0x00128048 File Offset: 0x00126648
	internal static $ArrayType$$$BY0BI@$$CB_W ??_C@_1DA@KHKPDDCG@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAA?$AAD?$AAV?$AAA?$AAN?$AAT?$AAA?$AAG?$AAE?$AA?$AA@;

	// Token: 0x0400026A RID: 618 RVA: 0x00128020 File Offset: 0x00126620
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@DIKGAGGJ@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAP?$AAL?$AAU?$AAS?$AA?$AA@;

	// Token: 0x0400026B RID: 619 RVA: 0x00127FE8 File Offset: 0x001265E8
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@MKLKMGMF@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAP?$AAR?$AAO?$AAF?$AAE?$AAS?$AAS?$AAI?$AAO?$AAN?$AAA?$AAL?$AA?$AA@;

	// Token: 0x0400026C RID: 620 RVA: 0x00127FA0 File Offset: 0x001265A0
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@DEEBENKL@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAP?$AAR?$AAO?$AAF?$AAE?$AAS?$AAS?$AAI?$AAO?$AAN?$AAA?$AAL?$AA_?$AAA?$AAS?$AAI?$AAA?$AAN@;

	// Token: 0x0400026D RID: 621 RVA: 0x00127F68 File Offset: 0x00126568
	internal static $ArrayType$$$BY0BF@$$CB_W ??_C@_1CK@LDMKDIGC@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAA?$AAR?$AAA?$AAB?$AAI?$AAC?$AA?$AA@;

	// Token: 0x0400026E RID: 622 RVA: 0x00127F20 File Offset: 0x00126520
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@LICJENPA@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAA?$AAD?$AAV?$AAA?$AAN?$AAT?$AAA?$AAG?$AAE?$AA_?$AAP?$AAD?$AAF?$AA_?$AAO?$AAU?$AAT?$AAP@;

	// Token: 0x0400026F RID: 623 RVA: 0x00127EE0 File Offset: 0x001264E0
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@MNICFOAG@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAP?$AAL?$AAU?$AAS?$AA_?$AAP?$AAD?$AAF?$AA_?$AAO?$AAU?$AAT?$AAP?$AAU?$AAT?$AA?$AA@;

	// Token: 0x04000270 RID: 624 RVA: 0x00127E90 File Offset: 0x00126490
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@IMNLABAB@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAP?$AAR?$AAO?$AAF?$AAE?$AAS?$AAS?$AAI?$AAO?$AAN?$AAA?$AAL?$AA_?$AAP?$AAD?$AAF?$AA_?$AAO@;

	// Token: 0x04000271 RID: 625 RVA: 0x00127E50 File Offset: 0x00126450
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@IOIOGAEI@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAC?$AAR?$AA_?$AAA?$AAR?$AAA?$AAB?$AAI?$AAC?$AA_?$AAP?$AAD?$AAF?$AA_?$AAO?$AAU?$AAT?$AAP?$AAU?$AAT?$AA?$AA@;

	// Token: 0x04000272 RID: 626 RVA: 0x00127E28 File Offset: 0x00126428
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@KBIPAADK@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAO?$AAM?$AAR?$AA?$AA@;

	// Token: 0x04000273 RID: 627 RVA: 0x00127E00 File Offset: 0x00126400
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@DGNKLKOM@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAI?$AAC?$AAR?$AA_?$AAP?$AAL?$AAU?$AAS?$AA?$AA@;

	// Token: 0x04000274 RID: 628 RVA: 0x00127DC8 File Offset: 0x001263C8
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@BBLHCAHB@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAI?$AAC?$AAR?$AA_?$AAP?$AAR?$AAO?$AAF?$AAE?$AAS?$AAS?$AAI?$AAO?$AAN?$AAA?$AAL?$AA?$AA@;

	// Token: 0x04000275 RID: 629 RVA: 0x00127D90 File Offset: 0x00126390
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@LDCMILLF@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAD?$AAO?$AAC?$AAU?$AAM?$AAE?$AAN?$AAT?$AA_?$AAW?$AAR?$AAI?$AAT?$AAE?$AAR?$AAS?$AA?$AA@;

	// Token: 0x04000276 RID: 630 RVA: 0x00127D50 File Offset: 0x00126350
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@EIBLANK@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAD?$AAO?$AAC?$AAU?$AAM?$AAE?$AAN?$AAT?$AA_?$AAW?$AAR?$AAI?$AAT?$AAE?$AAR?$AAS?$AA_?$AAP?$AAD?$AAF?$AA?$AA@;

	// Token: 0x04000277 RID: 631 RVA: 0x00127D20 File Offset: 0x00126320
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@OMNDIPEG@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAP?$AAR?$AAI?$AAN?$AAT?$AA_?$AAD?$AAR?$AAI?$AAV?$AAE?$AAR?$AA?$AA@;

	// Token: 0x04000278 RID: 632 RVA: 0x00127CE0 File Offset: 0x001262E0
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@JNEMOLCD@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAP?$AAR?$AAI?$AAN?$AAT?$AA_?$AAD?$AAR?$AAI?$AAV?$AAE?$AAR?$AA_?$AAS?$AAE?$AAR?$AAV?$AAE?$AAR?$AA?$AA@;

	// Token: 0x04000279 RID: 633 RVA: 0x00127CA0 File Offset: 0x001262A0
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@LLDGKADA@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAP?$AAR?$AAI?$AAN?$AAT?$AA_?$AAD?$AAR?$AAI?$AAV?$AAE?$AAR?$AA_?$AAN?$AAE?$AAT?$AAW?$AAO?$AAR?$AAK?$AA?$AA@;

	// Token: 0x0400027A RID: 634 RVA: 0x00127C80 File Offset: 0x00126280
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@HBHOFMGN@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAF?$AAO?$AAR?$AAM?$AAS?$AA?$AA@;

	// Token: 0x0400027B RID: 635 RVA: 0x00127C50 File Offset: 0x00126250
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@BBHDNFOH@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAM?$AAE?$AAD?$AAI?$AAA?$AA_?$AAW?$AAR?$AAI?$AAT?$AAE?$AAR?$AA?$AA@;

	// Token: 0x0400027C RID: 636 RVA: 0x00127C28 File Offset: 0x00126228
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@DBALPLPP@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAM?$AAE?$AAD?$AAI?$AAC?$AAA?$AAL?$AA?$AA@;

	// Token: 0x0400027D RID: 637 RVA: 0x00127BF8 File Offset: 0x001261F8
	internal static $ArrayType$$$BY0BF@$$CB_W ??_C@_1CK@DDBGJJCF@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAM?$AAE?$AAD?$AAI?$AAC?$AAA?$AAL?$AA_?$AA3?$AAD?$AA?$AA@;

	// Token: 0x0400027E RID: 638 RVA: 0x00127BB8 File Offset: 0x001261B8
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@DLEKBOKF@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAD?$AAI?$AAC?$AAO?$AAM?$AA_?$AAC?$AAO?$AAM?$AAM?$AAU?$AAN?$AAI?$AAC?$AAA?$AAT?$AAI?$AAO?$AAN?$AA?$AA@;

	// Token: 0x0400027F RID: 639 RVA: 0x00127B98 File Offset: 0x00126198
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@MDINKLBE@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAC?$AAC?$AAO?$AAW?$AA?$AA@;

	// Token: 0x04000280 RID: 640 RVA: 0x00127B70 File Offset: 0x00126170
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@IAIDGIFJ@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAV?$AAE?$AAC?$AAT?$AAO?$AAR?$AA?$AA@;

	// Token: 0x04000281 RID: 641 RVA: 0x00127B50 File Offset: 0x00126150
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@MHBPFLFE@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAC?$AAL?$AAO?$AAU?$AAD?$AA?$AA@;

	// Token: 0x04000282 RID: 642 RVA: 0x00127B28 File Offset: 0x00126128
	internal static $ArrayType$$$BY0BE@$$CB_W ??_C@_1CI@MOCLOHKG@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAA?$AAP?$AAP?$AA_?$AAS?$AAT?$AAO?$AAR?$AAE?$AA?$AA@;

	// Token: 0x04000283 RID: 643 RVA: 0x00127B08 File Offset: 0x00126108
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@GLJDECLG@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAB?$AAA?$AAS?$AAI?$AAC?$AA?$AA@;

	// Token: 0x04000284 RID: 644 RVA: 0x00127AE8 File Offset: 0x001260E8
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@GMOONNLH@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAH?$AAL?$AA7?$AA?$AA@;

	// Token: 0x04000285 RID: 645 RVA: 0x00127AB0 File Offset: 0x001260B0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@PJAKLBIH@?$AAL?$AA_?$AAS?$AAU?$AAP?$AAP?$AAO?$AAR?$AAT?$AA_?$AAM?$AAE?$AAD?$AAI?$AAA?$AA_?$AAS?$AAT?$AAR?$AAE?$AAA?$AAM?$AAI?$AAN?$AAG?$AA?$AA@;

	// Token: 0x04000286 RID: 646 RVA: 0x001281C0 File Offset: 0x001267C0
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19DIEJGBAD@?$AAl?$AAe?$AAa?$AAd?$AA?$AA@;

	// Token: 0x04000287 RID: 647 RVA: 0x001281D0 File Offset: 0x001267D0
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@PIIBKIMB@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?4?$AAL?$AAI?$AAC?$AA?$AA@;

	// Token: 0x04000288 RID: 648 RVA: 0x001281F0 File Offset: 0x001267F0
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@KDBDDAGO@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?4?$AAL?$AAI?$AAC?$AA?4?$AAK?$AAE?$AAY?$AA?$AA@;

	// Token: 0x04000289 RID: 649 RVA: 0x00128218 File Offset: 0x00126818
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19PDNMFEOO@?$AAe?$AAv?$AAa?$AAl?$AA?$AA@;

	// Token: 0x0400028A RID: 650 RVA: 0x00128230 File Offset: 0x00126830
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@HKNKDONM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAo?$AAc?$AAk?$AAs?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x0400028B RID: 651 RVA: 0x0012B708 File Offset: 0x00129D08
	internal static $ArrayType$$$BY01$$CB_W ??_C@_13NOLLCAOD@?$AA?$AA?$AA?$AA@;

	// Token: 0x0400028C RID: 652 RVA: 0x00128278 File Offset: 0x00126878
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@KJEEEGBE@?$AAL?$AAE?$AAA?$AAD?$AAU?$AAn?$AAl?$AAo?$AAc?$AAk?$AA?4?$AAt?$AAx?$AAt?$AA?$AA@;

	// Token: 0x0400028D RID: 653 RVA: 0x00128298 File Offset: 0x00126898
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19LJDFFCJJ@?$AA?$CF?$AAs?$AA?$CF?$AAs?$AA?$AA@;

	// Token: 0x0400028E RID: 654 RVA: 0x001282A8 File Offset: 0x001268A8
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@DFKENGJN@?$AA?$CF?$AAs?$AA?2?$AA?$CF?$AAs?$AA?$AA@;

	// Token: 0x0400028F RID: 655 RVA: 0x001282B8 File Offset: 0x001268B8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PCDCGJEE@?$AAl?$AAu?$AAd?$AA?$AA@;

	// Token: 0x04000290 RID: 656 RVA: 0x001282C0 File Offset: 0x001268C0
	internal static $ArrayType$$$BY02$$CB_W ??_C@_15LMEHFEOO@?$AAw?$AAt?$AA?$AA@;

	// Token: 0x04000291 RID: 657 RVA: 0x001282C8 File Offset: 0x001268C8
	internal static $ArrayType$$$BY02$$CB_W ??_C@_15GJMILFGI@?$AAa?$AAt?$AA?$AA@;

	// Token: 0x04000292 RID: 658 RVA: 0x001282D0 File Offset: 0x001268D0
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@COFFNCPN@?$AAT?$AAh?$AAe?$AA?5?$AAf?$AAo?$AAl?$AAl?$AAo?$AAw?$AAi?$AAn?$AAg?$AA?5?$AAL?$AAE?$AAA?$AAD?$AA?5?$AAU?$AAn?$AAl?$AAo?$AAc?$AAk?$AA?5?$AAK?$AAe?$AAy?$AAs?$AA?5?$AAw@;

	// Token: 0x04000293 RID: 659 RVA: 0x00128330 File Offset: 0x00126930
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19LDPNEPHK@?$AA?7?$AA?$CF?$AAs?$AA?6?$AA?$AA@;

	// Token: 0x04000294 RID: 660 RVA: 0x00128340 File Offset: 0x00126940
	internal static $ArrayType$$$BY06$$CB_W ??_C@_1O@DMLIHPFM@?$AAn?$AAo?$AAo?$AAp?$AAe?$AAn?$AA?$AA@;

	// Token: 0x04000295 RID: 661 RVA: 0x00128350 File Offset: 0x00126950
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@KOKAIDKL@?$AAn?$AAo?$AAt?$AAe?$AAp?$AAa?$AAd?$AA?4?$AAe?$AAx?$AAe?$AA?5?$AA?$CF?$AAs?$AA?$AA@;

	// Token: 0x04000296 RID: 662 RVA: 0x00125228 File Offset: 0x00123828
	internal static $ArrayType$$$BY0L@$$CBD aLicSig2;

	// Token: 0x04000297 RID: 663 RVA: 0x00125218 File Offset: 0x00123818
	internal static $ArrayType$$$BY09$$CBD aLicSig1;

	// Token: 0x04000298 RID: 664 RVA: 0x001D1944 File Offset: 0x001CFB44
	internal static int g_exp_day;

	// Token: 0x04000299 RID: 665 RVA: 0x001D1940 File Offset: 0x001CFB40
	internal static int g_exp_month;

	// Token: 0x0400029A RID: 666 RVA: 0x001D193C File Offset: 0x001CFB3C
	internal static int g_exp_year;

	// Token: 0x0400029B RID: 667 RVA: 0x001F1230 File Offset: 0x001EF430
	internal static int ?lastday@?BL@??L_IsSupportLocked@@YAHI@Z@4HA;

	// Token: 0x0400029C RID: 668 RVA: 0x001F122C File Offset: 0x001EF42C
	internal static int ?lastmonth@?BL@??L_IsSupportLocked@@YAHI@Z@4HA;

	// Token: 0x0400029D RID: 669 RVA: 0x001F1228 File Offset: 0x001EF428
	internal static int ?lastyear@?BL@??L_IsSupportLocked@@YAHI@Z@4HA;

	// Token: 0x0400029E RID: 670 RVA: 0x001F1148 File Offset: 0x001EF348
	internal static int g_bLicenseHasExpire;

	// Token: 0x0400029F RID: 671 RVA: 0x001F1144 File Offset: 0x001EF344
	internal static int g_bHasLicense;

	// Token: 0x040002A0 RID: 672 RVA: 0x001F114C File Offset: 0x001EF34C
	internal static int g_bIsEvalLicense;

	// Token: 0x040002A1 RID: 673 RVA: 0x001D1938 File Offset: 0x001CFB38
	internal static int g_nLastRet;

	// Token: 0x040002A2 RID: 674 RVA: 0x001F1140 File Offset: 0x001EF340
	internal static uint g_LastDevKeyLen;

	// Token: 0x040002A3 RID: 675 RVA: 0x001F0940 File Offset: 0x001EEB40
	internal static $ArrayType$$$BY0EAA@_W g_LastDevKey;

	// Token: 0x040002A4 RID: 676 RVA: 0x001D1930 File Offset: 0x001CFB30
	internal unsafe static _SUPPORTLOCKS* paSupportLocks;

	// Token: 0x040002A5 RID: 677 RVA: 0x001EFBA0 File Offset: 0x001EDDA0
	internal static $ArrayType$$$BY0CE@U_SUPPORTLOCKS@@ aSupportLocks;

	// Token: 0x040002A6 RID: 678 RVA: 0x001D1810 File Offset: 0x001CFA10
	internal static $ArrayType$$$BY0CE@PEB_W g_szUnlocks;

	// Token: 0x040002A7 RID: 679 RVA: 0x001F093C File Offset: 0x001EEB3C
	internal static int g_nBringNagMsg;

	// Token: 0x040002A8 RID: 680 RVA: 0x00125190 File Offset: 0x00123790
	internal static $ArrayType$$$BY0EC@$$CB_W aDefaultDevKey;

	// Token: 0x040002A9 RID: 681 RVA: 0x001F0938 File Offset: 0x001EEB38
	internal static uint g_nLicVerMinor;

	// Token: 0x040002AA RID: 682 RVA: 0x001F0934 File Offset: 0x001EEB34
	internal static uint g_nLicVerMajor;

	// Token: 0x040002AB RID: 683 RVA: 0x001D37D8 File Offset: 0x001D19D8
	public static method __m2mep@?CheckEvalLicense@?A0xaa92eea2@@$$FYAXXZ;

	// Token: 0x040002AC RID: 684 RVA: 0x001D38A8 File Offset: 0x001D1AA8
	public static method __m2mep@?CheckDefaultLicense@@$$FYAXXZ;

	// Token: 0x040002AD RID: 685 RVA: 0x001D2E98 File Offset: 0x001D1098
	public static method __m2mep@??$wcscpy_s@$0BAE@@@$$FYAHAEAY0BAE@_WPEB_W@Z;

	// Token: 0x040002AE RID: 686 RVA: 0x001D2E88 File Offset: 0x001D1088
	public static method __m2mep@??$wcscat_s@$0BAE@@@$$FYAHAEAY0BAE@_WPEB_W@Z;

	// Token: 0x040002AF RID: 687 RVA: 0x001D2E78 File Offset: 0x001D1078
	public static method __m2mep@??$L_CompareMemory@_W_W@LT_Namespace@@$$FYAHPEB_W0_K@Z;

	// Token: 0x040002B0 RID: 688 RVA: 0x001D2E68 File Offset: 0x001D1068
	public static method __m2mep@??$L_CompareMemory@XX@LT_Namespace@@$$FYAHPEBX0_K@Z;

	// Token: 0x040002B1 RID: 689 RVA: 0x001D2E58 File Offset: 0x001D1058
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xaa92eea2@@$$J0YAHXZ;

	// Token: 0x040002B2 RID: 690 RVA: 0x001D2E48 File Offset: 0x001D1048
	public static method __m2mep@?wcsrchr@@$$FYAPEA_WPEA_W_W@Z;

	// Token: 0x040002B3 RID: 691 RVA: 0x00128370 File Offset: 0x00126970
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@CDDGOEG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAi?$AAr?$AAr?$AAo?$AAr?$AA?4?$AAc?$AAp@;

	// Token: 0x040002B4 RID: 692 RVA: 0x001D2E38 File Offset: 0x001D1038
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x5473a101@@$$J0YAHXZ;

	// Token: 0x040002B5 RID: 693 RVA: 0x001283C0 File Offset: 0x001269C0
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@IEEIGIOO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAO?$AAp?$AAt?$AAP?$AAa?$AAl?$AA?4?$AAc?$AAp@;

	// Token: 0x040002B6 RID: 694 RVA: 0x001D2E28 File Offset: 0x001D1028
	public static method __m2mep@??$L_SetMemory@U_OPTPALSTRUCT@@@LT_Namespace@@$$FYAXPEAU_OPTPALSTRUCT@@H_K@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x001D2E18 File Offset: 0x001D1018
	public static method __m2mep@??$L_SetMemory@U_COLORGROUP@@@LT_Namespace@@$$FYAXPEAU_COLORGROUP@@H_K@Z;

	// Token: 0x040002B8 RID: 696 RVA: 0x001D2E08 File Offset: 0x001D1008
	public static method __m2mep@??$L_MoveMemory@UtagRGBQUAD@@U1@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@PEBU1@_K@Z;

	// Token: 0x040002B9 RID: 697 RVA: 0x00128410 File Offset: 0x00126A10
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@PFPBDHLM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAO?$AAs?$AAy?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002BA RID: 698 RVA: 0x00128450 File Offset: 0x00126A50
	internal static $ArrayType$$$BY02$$CB_W ??_C@_15CCNBFLCB@?$AAL?$AAD?$AA?$AA@;

	// Token: 0x040002BB RID: 699 RVA: 0x001D2DF8 File Offset: 0x001D0FF8
	public static method __m2mep@?DeleteFile@@$$J0YAHPEB_W@Z;

	// Token: 0x040002BC RID: 700 RVA: 0x001D2DE8 File Offset: 0x001D0FE8
	public static method __m2mep@?GetTempFileName@@$$J0YAIPEB_W0IPEA_W@Z;

	// Token: 0x040002BD RID: 701 RVA: 0x0012BFB8 File Offset: 0x0012A5B8
	unsafe static int** __unep@?L_OsClose@@$$J0YAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x040002BE RID: 702 RVA: 0x0012BFC0 File Offset: 0x0012A5C0
	unsafe static int** __unep@?L_OsOpen@@$$J0YAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x040002BF RID: 703 RVA: 0x00128460 File Offset: 0x00126A60
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@PNAKFIIM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAO?$AAv?$AAe?$AAr?$AAl?$AAa?$AAy?$AAs?$AA?4@;

	// Token: 0x040002C0 RID: 704 RVA: 0x001D2DD8 File Offset: 0x001D0FD8
	public static method __m2mep@??$L_CopyMemory@_W_W@LT_Namespace@@$$FYAXPEA_WPEB_W_K@Z;

	// Token: 0x040002C1 RID: 705 RVA: 0x001284B0 File Offset: 0x00126AB0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@DBBMNJAF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAa?$AAl?$AAe?$AAt?$AAt?$AAe?$AA?4?$AAc@;

	// Token: 0x040002C2 RID: 706 RVA: 0x00124D90 File Offset: 0x00123390
	internal static $ArrayType$$$BY0BAA@$$CBUtagRGBQUAD@@ g_Fixed256Palette;

	// Token: 0x040002C3 RID: 707 RVA: 0x00124B90 File Offset: 0x00123190
	internal static $ArrayType$$$BY0IA@$$CBUtagRGBQUAD@@ g_Fixed128Palette;

	// Token: 0x040002C4 RID: 708 RVA: 0x00124A90 File Offset: 0x00123090
	internal static $ArrayType$$$BY0EA@$$CBUtagRGBQUAD@@ g_Fixed64Palette;

	// Token: 0x040002C5 RID: 709 RVA: 0x00124A10 File Offset: 0x00123010
	internal static $ArrayType$$$BY0CA@$$CBUtagRGBQUAD@@ g_Fixed32Palette;

	// Token: 0x040002C6 RID: 710 RVA: 0x001249D0 File Offset: 0x00122FD0
	internal static $ArrayType$$$BY0BA@$$CBUtagRGBQUAD@@ g_Fixed16Palette;

	// Token: 0x040002C7 RID: 711 RVA: 0x001249B0 File Offset: 0x00122FB0
	internal static $ArrayType$$$BY07$$CBUtagRGBQUAD@@ g_Fixed8Palette;

	// Token: 0x040002C8 RID: 712 RVA: 0x001249A0 File Offset: 0x00122FA0
	internal static $ArrayType$$$BY03$$CBUtagRGBQUAD@@ g_Fixed4Palette;

	// Token: 0x040002C9 RID: 713 RVA: 0x00124388 File Offset: 0x00122988
	internal static $ArrayType$$$BY01$$CBUtagRGBQUAD@@ g_Fixed2Palette;

	// Token: 0x040002CA RID: 714 RVA: 0x001245A0 File Offset: 0x00122BA0
	internal static $ArrayType$$$BY0BAA@$$CBUtagRGBQUAD@@ g_NetscapePalette;

	// Token: 0x040002CB RID: 715 RVA: 0x001D2DC8 File Offset: 0x001D0FC8
	public static method __m2mep@??$L_CopyMemory@EUtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAEPEBUtagRGBQUAD@@_K@Z;

	// Token: 0x040002CC RID: 716 RVA: 0x001D2DB8 File Offset: 0x001D0FB8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x67741020@@$$J0YAHXZ;

	// Token: 0x040002CD RID: 717 RVA: 0x00128500 File Offset: 0x00126B00
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@OLDJBOH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAe?$AAd?$AAi?$AAr?$AAe?$AAc?$AAt?$AA?4@;

	// Token: 0x040002CE RID: 718 RVA: 0x00128550 File Offset: 0x00126B50
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@NKMNDNMJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAe?$AAs?$AAa?$AAm?$AAp?$AAl?$AAe?$AA?4@;

	// Token: 0x040002CF RID: 719 RVA: 0x001F123C File Offset: 0x001EF43C
	internal static int ?lastday@?NF@??L_StartResizeBitmap2@@YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z@4HA;

	// Token: 0x040002D0 RID: 720 RVA: 0x001F1238 File Offset: 0x001EF438
	internal static int ?lastmonth@?NF@??L_StartResizeBitmap2@@YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z@4HA;

	// Token: 0x040002D1 RID: 721 RVA: 0x001F1234 File Offset: 0x001EF434
	internal static int ?lastyear@?NF@??L_StartResizeBitmap2@@YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z@4HA;

	// Token: 0x040002D2 RID: 722 RVA: 0x00124590 File Offset: 0x00122B90
	internal static $ArrayType$$$BY03$$CBM zero4;

	// Token: 0x040002D3 RID: 723 RVA: 0x001D2DA8 File Offset: 0x001D0FA8
	public static method __m2mep@??$L_CopyMemory@MM@LT_Namespace@@$$FYAXPEAMPEBM_K@Z;

	// Token: 0x040002D4 RID: 724 RVA: 0x001D2D98 File Offset: 0x001D0F98
	public static method __m2mep@??$L_CopyMemory@FF@LT_Namespace@@$$FYAXPEAFPEBF_K@Z;

	// Token: 0x040002D5 RID: 725 RVA: 0x001D2D88 File Offset: 0x001D0F88
	public static method __m2mep@??$L_CopyMemory@II@LT_Namespace@@$$FYAXPEAIPEBI_K@Z;

	// Token: 0x040002D6 RID: 726 RVA: 0x001D2D78 File Offset: 0x001D0F78
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x823a4763@@$$J0YAHXZ;

	// Token: 0x040002D7 RID: 727 RVA: 0x001285A0 File Offset: 0x00126BA0
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@GNFHPEBM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAe?$AAs?$AAi?$AAz?$AAe?$AA?4?$AAc?$AAp@;

	// Token: 0x040002D8 RID: 728 RVA: 0x001D2D68 File Offset: 0x001D0F68
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x6edec9f6@@$$J0YAHXZ;

	// Token: 0x040002D9 RID: 729 RVA: 0x001285F0 File Offset: 0x00126BF0
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@GDOEJEIJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAo?$AAt?$AAa?$AAt?$AAe?$AA?4?$AAc?$AAp@;

	// Token: 0x040002DA RID: 730 RVA: 0x00124390 File Offset: 0x00122990
	internal static $ArrayType$$$BY0IA@$$CBI dw1BitMasks;

	// Token: 0x040002DB RID: 731 RVA: 0x0011B6E0 File Offset: 0x00119CE0
	internal static $ArrayType$$$BY0CDCJ@$$CBH g_nSinTable;

	// Token: 0x040002DC RID: 732 RVA: 0x001D2D58 File Offset: 0x001D0F58
	public static method __m2mep@??$L_SetMemory@PEAE@LT_Namespace@@$$FYAXPEAPEAEH_K@Z;

	// Token: 0x040002DD RID: 733 RVA: 0x001D2D48 File Offset: 0x001D0F48
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x9e47541e@@$$J0YAHXZ;

	// Token: 0x040002DE RID: 734 RVA: 0x00128638 File Offset: 0x00126C38
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@EHIHNBNL@?$AAL?$AA_?$AAG?$AAe?$AAt?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAR?$AAo?$AAw?$AA?$AA@;

	// Token: 0x040002DF RID: 735 RVA: 0x00128658 File Offset: 0x00126C58
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@OGHHJPPI@?$AAL?$AA_?$AAG?$AAe?$AAt?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAR?$AAo?$AAw?$AAC?$AAo?$AAl?$AA?$AA@;

	// Token: 0x040002E0 RID: 736 RVA: 0x00128680 File Offset: 0x00126C80
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@KNNOCKOF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAo?$AAw?$AAC?$AAo?$AAl?$AA?4?$AAc?$AAp@;

	// Token: 0x040002E1 RID: 737 RVA: 0x001286C8 File Offset: 0x00126CC8
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@EKHNIOLI@?$AAL?$AA_?$AAP?$AAu?$AAt?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAR?$AAo?$AAw?$AA?$AA@;

	// Token: 0x040002E2 RID: 738 RVA: 0x001286E8 File Offset: 0x00126CE8
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@DDFHNPIG@?$AAL?$AA_?$AAP?$AAu?$AAt?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAR?$AAo?$AAw?$AAC?$AAo?$AAl?$AA?$AA@;

	// Token: 0x040002E3 RID: 739 RVA: 0x00128710 File Offset: 0x00126D10
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@HNHEGPJD@?$AAL?$AA_?$AAP?$AAu?$AAt?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAC?$AAo?$AAl?$AA?$AA@;

	// Token: 0x040002E4 RID: 740 RVA: 0x00128730 File Offset: 0x00126D30
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@NOIODPJJ@?$AAL?$AA_?$AAP?$AAu?$AAt?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAR?$AAo?$AAw?$AAS?$AAe?$AAg?$AAm?$AAe?$AAn?$AAt?$AAs?$AA?$AA@;

	// Token: 0x040002E5 RID: 741 RVA: 0x0011A6E0 File Offset: 0x00118CE0
	internal static $ArrayType$$$BY1BAA@7$$CBG aRuns;

	// Token: 0x040002E6 RID: 742 RVA: 0x0011A2E0 File Offset: 0x001188E0
	internal static $ArrayType$$$BY0BAA@$$CBH aRunLengths;

	// Token: 0x040002E7 RID: 743 RVA: 0x0011A2D8 File Offset: 0x001188D8
	internal static $ArrayType$$$BY07$$CBE NotLeftBits;

	// Token: 0x040002E8 RID: 744 RVA: 0x0011A2D0 File Offset: 0x001188D0
	internal static $ArrayType$$$BY07$$CBE LeftBits;

	// Token: 0x040002E9 RID: 745 RVA: 0x0011A2C8 File Offset: 0x001188C8
	internal static $ArrayType$$$BY07$$CBE cRightMask_7;

	// Token: 0x040002EA RID: 746 RVA: 0x0011A2C0 File Offset: 0x001188C0
	internal static $ArrayType$$$BY07$$CBE cLeftMask_7;

	// Token: 0x040002EB RID: 747 RVA: 0x0011A2BC File Offset: 0x001188BC
	internal static $ArrayType$$$BY03$$CBE cRightMask_6;

	// Token: 0x040002EC RID: 748 RVA: 0x0011A2B8 File Offset: 0x001188B8
	internal static $ArrayType$$$BY03$$CBE cLeftMask_6;

	// Token: 0x040002ED RID: 749 RVA: 0x0011A2B0 File Offset: 0x001188B0
	internal static $ArrayType$$$BY07$$CBE cRightMask_5;

	// Token: 0x040002EE RID: 750 RVA: 0x0011A2A8 File Offset: 0x001188A8
	internal static $ArrayType$$$BY07$$CBE cLeftMask_5;

	// Token: 0x040002EF RID: 751 RVA: 0x0011A2A4 File Offset: 0x001188A4
	internal static $ArrayType$$$BY01$$CBE cRightMask_4;

	// Token: 0x040002F0 RID: 752 RVA: 0x0011A2A0 File Offset: 0x001188A0
	internal static $ArrayType$$$BY01$$CBE cLeftMask_4;

	// Token: 0x040002F1 RID: 753 RVA: 0x0011A298 File Offset: 0x00118898
	internal static $ArrayType$$$BY07$$CBE cRightMask_3;

	// Token: 0x040002F2 RID: 754 RVA: 0x0011A290 File Offset: 0x00118890
	internal static $ArrayType$$$BY07$$CBE cLeftMask_3;

	// Token: 0x040002F3 RID: 755 RVA: 0x0011A28C File Offset: 0x0011888C
	internal static $ArrayType$$$BY03$$CBE cRightMask_2;

	// Token: 0x040002F4 RID: 756 RVA: 0x0011A288 File Offset: 0x00118888
	internal static $ArrayType$$$BY03$$CBE cLeftMask_2;

	// Token: 0x040002F5 RID: 757 RVA: 0x0011A280 File Offset: 0x00118880
	internal static $ArrayType$$$BY07$$CBE cRightMask_1;

	// Token: 0x040002F6 RID: 758 RVA: 0x00119FC8 File Offset: 0x001185C8
	internal static $ArrayType$$$BY07$$CBE cLeftMask_1;

	// Token: 0x040002F7 RID: 759 RVA: 0x001D2D38 File Offset: 0x001D0F38
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xa739f65a@@$$J0YAHXZ;

	// Token: 0x040002F8 RID: 760 RVA: 0x0012BFC8 File Offset: 0x0012A5C8
	unsafe static int** __unep@?L_OsSeek@@$$J0YA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x040002F9 RID: 761 RVA: 0x0012BFD8 File Offset: 0x0012A5D8
	unsafe static int** __unep@?L_OsRead@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x040002FA RID: 762 RVA: 0x0012BFD0 File Offset: 0x0012A5D0
	unsafe static int** __unep@?L_OsWrite@@$$J0YAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x040002FB RID: 763 RVA: 0x00128760 File Offset: 0x00126D60
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@PLECLGDD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAS?$AAc?$AAr?$AAa?$AAm?$AAb?$AAl?$AAe?$AA?4@;

	// Token: 0x040002FC RID: 764 RVA: 0x001D2D28 File Offset: 0x001D0F28
	public static method __m2mep@??$L_SetMemory@U_ENCRYPTTABLE@@@LT_Namespace@@$$FYAXPEAU_ENCRYPTTABLE@@H_K@Z;

	// Token: 0x040002FD RID: 765 RVA: 0x001D2D18 File Offset: 0x001D0F18
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x4f81d290@@$$J0YAHXZ;

	// Token: 0x040002FE RID: 766 RVA: 0x001287B0 File Offset: 0x00126DB0
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@BNKOBAKM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAS?$AAh?$AAe?$AAa?$AAr?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x040002FF RID: 767 RVA: 0x001D2D08 File Offset: 0x001D0F08
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xb115dc62@@$$J0YAHXZ;

	// Token: 0x04000300 RID: 768 RVA: 0x00128800 File Offset: 0x00126E00
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@EKHLPLNL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAS?$AAi?$AAz?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000301 RID: 769 RVA: 0x001F1248 File Offset: 0x001EF448
	internal static int ?lastday@?BL@??L_StartResize@@YAHHHHHPEAPEAX@Z@4HA;

	// Token: 0x04000302 RID: 770 RVA: 0x001F1244 File Offset: 0x001EF444
	internal static int ?lastmonth@?BL@??L_StartResize@@YAHHHHHPEAPEAX@Z@4HA;

	// Token: 0x04000303 RID: 771 RVA: 0x001F1240 File Offset: 0x001EF440
	internal static int ?lastyear@?BL@??L_StartResize@@YAHHHHHPEAPEAX@Z@4HA;

	// Token: 0x04000304 RID: 772 RVA: 0x001D2CF8 File Offset: 0x001D0EF8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x7567163c@@$$J0YAHXZ;

	// Token: 0x04000305 RID: 773 RVA: 0x00128840 File Offset: 0x00126E40
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@DMJGNAIB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAS?$AAu?$AAp?$AAe?$AAr?$AAC?$AAm?$AAp?$AA?4@;

	// Token: 0x04000306 RID: 774 RVA: 0x00128888 File Offset: 0x00126E88
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@NNJMMGFL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAp?$AA?4?$AAC?$AAm?$AAp?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000307 RID: 775 RVA: 0x001288C8 File Offset: 0x00126EC8
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@GCNMNOOK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAF?$AAa?$AAx?$AA?4?$AAF?$AAa?$AAx?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000308 RID: 776 RVA: 0x00128908 File Offset: 0x00126F08
	internal static $ArrayType$$$BY0BF@$$CB_W ??_C@_1CK@FLAKMDMK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAp?$AA?$AA@;

	// Token: 0x04000309 RID: 777 RVA: 0x00128938 File Offset: 0x00126F38
	internal static $ArrayType$$$BY0BF@$$CB_W ??_C@_1CK@KBJMCFDK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x0400030A RID: 778 RVA: 0x00128968 File Offset: 0x00126F68
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@IPLLNGFJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400030B RID: 779 RVA: 0x001289A0 File Offset: 0x00126FA0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@PPDKHKEA@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAF?$AAa?$AAx?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400030C RID: 780 RVA: 0x001289D8 File Offset: 0x00126FD8
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@NJAILEFF@fltLoadBuffer?$AA@;

	// Token: 0x0400030D RID: 781 RVA: 0x001289E8 File Offset: 0x00126FE8
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@POMEJLMN@fltSaveBuffer?$AA@;

	// Token: 0x0400030E RID: 782 RVA: 0x001D2CE8 File Offset: 0x001D0EE8
	public static method __m2mep@?LoadSuperCmpFilter@@$$FYAHH@Z;

	// Token: 0x0400030F RID: 783 RVA: 0x001D2CD8 File Offset: 0x001D0ED8
	public static method __m2mep@?UnloadSuperCmpFilter@@$$FYAXH@Z;

	// Token: 0x04000310 RID: 784 RVA: 0x001D2CC8 File Offset: 0x001D0EC8
	public static method __m2mep@?IsSuperCompressedFiltersOk@@$$FYAHH@Z;

	// Token: 0x04000311 RID: 785 RVA: 0x001D2CB8 File Offset: 0x001D0EB8
	public static method __m2mep@?CallSuperCompressedLoadBuffer@@$$FYAHHPEAE_K0HHHIPEAXI@Z;

	// Token: 0x04000312 RID: 786 RVA: 0x001D2CA8 File Offset: 0x001D0EA8
	public static method __m2mep@?CallSuperCompressedSaveBuffer@@$$FYAHHPEAEPEAUtagBITMAPINFOHEADER@@0PEA_KHII0H@Z;

	// Token: 0x04000313 RID: 787 RVA: 0x001D2C98 File Offset: 0x001D0E98
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xb79c9695@@$$J0YAHXZ;

	// Token: 0x04000314 RID: 788 RVA: 0x001F1154 File Offset: 0x001EF354
	internal static uint g_cyScreenDpi;

	// Token: 0x04000315 RID: 789 RVA: 0x001F1150 File Offset: 0x001EF350
	internal static uint g_cxScreenDpi;

	// Token: 0x04000316 RID: 790 RVA: 0x001289F7 File Offset: 0x00126FF7
	internal static bool ?value@?$integral_constant@_N$00@tr1@std@@2_NB;

	// Token: 0x04000317 RID: 791 RVA: 0x001289F6 File Offset: 0x00126FF6
	internal static bool ?value@?$integral_constant@_N$0A@@tr1@std@@2_NB;

	// Token: 0x04000318 RID: 792 RVA: 0x001D37C8 File Offset: 0x001D19C8
	public static method __m2mep@?Managed_LeadThreadCreateAndRun@?A0x08b93de0@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x04000319 RID: 793 RVA: 0x001D2C88 File Offset: 0x001D0E88
	public static method __m2mep@?MessageBox@@$$J0YAHPEAUHWND__@@PEB_W1I@Z;

	// Token: 0x0400031A RID: 794 RVA: 0x0012E538 File Offset: 0x0012CB38
	unsafe static int** __unep@?CreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4@Z;

	// Token: 0x0400031B RID: 795 RVA: 0x001289F8 File Offset: 0x00126FF8
	internal static $ArrayType$$$BY0P@$$CB_W ??_C@_1BO@EDMIDJJH@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400031C RID: 796 RVA: 0x001F11A8 File Offset: 0x001EF3A8
	internal static InitLEADTOOLSKernelClass g_InitLEADTOOLSKernelClass;

	// Token: 0x0400031D RID: 797 RVA: 0x001171C0 File Offset: 0x001157C0
	internal static method g_InitLEADTOOLSKernelClass$initializer$;

	// Token: 0x0400031E RID: 798 RVA: 0x001EFFE4 File Offset: 0x001EE1E4
	internal static uint _uTlsSlots;

	// Token: 0x0400031F RID: 799 RVA: 0x001F0020 File Offset: 0x001EE220
	internal static $ArrayType$$$BY0EAA@E _aTlsSlots;

	// Token: 0x04000320 RID: 800 RVA: 0x001EFFF8 File Offset: 0x001EE1F8
	internal static _RTL_CRITICAL_SECTION _critTls;

	// Token: 0x04000321 RID: 801 RVA: 0x001F1164 File Offset: 0x001EF364
	internal static int g_dwMaxHandleCountLock;

	// Token: 0x04000322 RID: 802 RVA: 0x001D180C File Offset: 0x001CFA0C
	internal static uint g_dwMaxHandleCount;

	// Token: 0x04000323 RID: 803 RVA: 0x001F0420 File Offset: 0x001EE620
	internal static _THREADDATA g_ltkrnThreadData;

	// Token: 0x04000324 RID: 804 RVA: 0x001D1808 File Offset: 0x001CFA08
	internal static uint g_dwTlsIndex;

	// Token: 0x04000325 RID: 805 RVA: 0x001F1160 File Offset: 0x001EF360
	internal static int g_bBitmapHandleDetector;

	// Token: 0x04000326 RID: 806 RVA: 0x001F115C File Offset: 0x001EF35C
	internal static int g_bCheckLockCount;

	// Token: 0x04000327 RID: 807 RVA: 0x001F06F8 File Offset: 0x001EE8F8
	internal unsafe static HWND__* g_hWndNag;

	// Token: 0x04000328 RID: 808 RVA: 0x001F1158 File Offset: 0x001EF358
	internal static int g_bSkipNag;

	// Token: 0x04000329 RID: 809 RVA: 0x001D17C4 File Offset: 0x001CF9C4
	internal static int g_bFirstNag;

	// Token: 0x0400032A RID: 810 RVA: 0x00128A20 File Offset: 0x00127020
	internal static $ArrayType$$$BY0GH@$$CB_W ??_C@_1MO@ONEAPBFO@?$AAS?$AAO?$AAF?$AAT?$AAW?$AAA?$AAR?$AAE?$AA?2?$AAW?$AAo?$AAw?$AA6?$AA4?$AA3?$AA2?$AAN?$AAo?$AAd?$AAe?$AA?2?$AAM?$AAi?$AAc?$AAr?$AAo?$AAs?$AAo?$AAf?$AAt?$AA?2?$AAW@;

	// Token: 0x0400032B RID: 811 RVA: 0x00128AF0 File Offset: 0x001270F0
	internal static $ArrayType$$$BY0FL@$$CB_W ??_C@_1LG@HNJBBBHP@?$AAS?$AAO?$AAF?$AAT?$AAW?$AAA?$AAR?$AAE?$AA?2?$AAM?$AAi?$AAc?$AAr?$AAo?$AAs?$AAo?$AAf?$AAt?$AA?2?$AAW?$AAi?$AAn?$AAd?$AAo?$AAw?$AAs?$AA?2?$AAC?$AAu?$AAr?$AAr?$AAe@;

	// Token: 0x0400032C RID: 812 RVA: 0x00128BA8 File Offset: 0x001271A8
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@CBMLAMC@?$AAI?$AAn?$AAs?$AAt?$AAa?$AAl?$AAl?$AAL?$AAo?$AAc?$AAa?$AAt?$AAi?$AAo?$AAn?$AA?$AA@;

	// Token: 0x0400032D RID: 813 RVA: 0x00128BD0 File Offset: 0x001271D0
	internal static $ArrayType$$$BY0GH@$$CB_W ??_C@_1MO@MMFDMNHM@?$AAS?$AAO?$AAF?$AAT?$AAW?$AAA?$AAR?$AAE?$AA?2?$AAW?$AAo?$AAw?$AA6?$AA4?$AA3?$AA2?$AAN?$AAo?$AAd?$AAe?$AA?2?$AAM?$AAi?$AAc?$AAr?$AAo?$AAs?$AAo?$AAf?$AAt?$AA?2?$AAW@;

	// Token: 0x0400032E RID: 814 RVA: 0x00128CA0 File Offset: 0x001272A0
	internal static $ArrayType$$$BY0FL@$$CB_W ??_C@_1LG@FMICCNFN@?$AAS?$AAO?$AAF?$AAT?$AAW?$AAA?$AAR?$AAE?$AA?2?$AAM?$AAi?$AAc?$AAr?$AAo?$AAs?$AAo?$AAf?$AAt?$AA?2?$AAW?$AAi?$AAn?$AAd?$AAo?$AAw?$AAs?$AA?2?$AAC?$AAu?$AAr?$AAr?$AAe@;

	// Token: 0x0400032F RID: 815 RVA: 0x00128D60 File Offset: 0x00127360
	internal static $ArrayType$$$BY0GH@$$CB_W ??_C@_1MO@FCNFANIE@?$AAS?$AAO?$AAF?$AAT?$AAW?$AAA?$AAR?$AAE?$AA?2?$AAW?$AAo?$AAw?$AA6?$AA4?$AA3?$AA2?$AAN?$AAo?$AAd?$AAe?$AA?2?$AAM?$AAi?$AAc?$AAr?$AAo?$AAs?$AAo?$AAf?$AAt?$AA?2?$AAW@;

	// Token: 0x04000330 RID: 816 RVA: 0x00128E30 File Offset: 0x00127430
	internal static $ArrayType$$$BY0FL@$$CB_W ??_C@_1LG@MCAEONKF@?$AAS?$AAO?$AAF?$AAT?$AAW?$AAA?$AAR?$AAE?$AA?2?$AAM?$AAi?$AAc?$AAr?$AAo?$AAs?$AAo?$AAf?$AAt?$AA?2?$AAW?$AAi?$AAn?$AAd?$AAo?$AAw?$AAs?$AA?2?$AAC?$AAu?$AAr?$AAr?$AAe@;

	// Token: 0x04000331 RID: 817 RVA: 0x00128EF0 File Offset: 0x001274F0
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@CMBABILP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAU?$AAt?$AAi?$AAl?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000332 RID: 818 RVA: 0x00128F30 File Offset: 0x00127530
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@EJBALEBG@?$AAK?$AAe?$AAr?$AAn?$AAe?$AAl?$AA3?$AA2?$AA?4?$AAd?$AAl?$AAl?$AA?$AA@;

	// Token: 0x04000333 RID: 819 RVA: 0x00128F50 File Offset: 0x00127550
	internal static $ArrayType$$$BY0BG@$$CBD ??_C@_0BG@LAPOCMAN@GetProcessHandleCount?$AA@;

	// Token: 0x04000334 RID: 820 RVA: 0x00128F68 File Offset: 0x00127568
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@POBEJODJ@?$AAC?$AA?3?$AA?2?$AAl?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA_?$AAt?$AAr?$AAa?$AAc?$AAe?$AA?4?$AAt?$AAx?$AAt?$AA?$AA@;

	// Token: 0x04000335 RID: 821 RVA: 0x00128F98 File Offset: 0x00127598
	internal static $ArrayType$$$BY02$$CBD ??_C@_02PCIJFNDE@?$AN?6?$AA@;

	// Token: 0x04000336 RID: 822 RVA: 0x00129020 File Offset: 0x00127620
	internal static $ArrayType$$$BY09$$CB_W ?szCOMServer@?1??IsRunningAsCOMServer@@YAHXZ@4QB_WB;

	// Token: 0x04000337 RID: 823 RVA: 0x001F1268 File Offset: 0x001EF468
	internal static int ?bIsRunningAsCOMServer@?1??IsRunningAsCOMServer@@YAHXZ@4HA;

	// Token: 0x04000338 RID: 824 RVA: 0x001D1E04 File Offset: 0x001D0004
	internal static int ?bFirstCheck@?1??IsRunningAsCOMServer@@YAHXZ@4HA;

	// Token: 0x04000339 RID: 825 RVA: 0x00129008 File Offset: 0x00127608
	internal static $ArrayType$$$BY0M@$$CB_W ?szSvcHost@?BB@??IsRunningAsCOMServer2@?A0x90fa9cd7@@YAHXZ@4QB_WB;

	// Token: 0x0400033A RID: 826 RVA: 0x001F1264 File Offset: 0x001EF464
	internal static int ?bIsRunningAsCOMServer@?1??IsRunningAsCOMServer2@?A0x90fa9cd7@@YAHXZ@4HA;

	// Token: 0x0400033B RID: 827 RVA: 0x001D1E00 File Offset: 0x001D0000
	internal static int ?bFirstCheck@?1??IsRunningAsCOMServer2@?A0x90fa9cd7@@YAHXZ@4HA;

	// Token: 0x0400033C RID: 828 RVA: 0x001F1260 File Offset: 0x001EF460
	internal static int ?bIsRunningAsWindowsService@?1??IsRunningAsWindowsService@@YAHXZ@4HA;

	// Token: 0x0400033D RID: 829 RVA: 0x001D1DFC File Offset: 0x001CFFFC
	internal static int ?bFirstCheck@?1??IsRunningAsWindowsService@@YAHXZ@4HA;

	// Token: 0x0400033E RID: 830 RVA: 0x00128FF0 File Offset: 0x001275F0
	internal static $ArrayType$$$BY0L@$$CB_W ?szApache@?1??IsRunningUnderWebServer@@YAHXZ@4QB_WB;

	// Token: 0x0400033F RID: 831 RVA: 0x00128FD0 File Offset: 0x001275D0
	internal static $ArrayType$$$BY0P@$$CB_W ?szWcfSvcHost@?1??IsRunningUnderWebServer@@YAHXZ@4QB_WB;

	// Token: 0x04000340 RID: 832 RVA: 0x00128FB8 File Offset: 0x001275B8
	internal static $ArrayType$$$BY0L@$$CB_W ?szCassini@?1??IsRunningUnderWebServer@@YAHXZ@4QB_WB;

	// Token: 0x04000341 RID: 833 RVA: 0x00128FA0 File Offset: 0x001275A0
	internal static $ArrayType$$$BY08$$CB_W ?szIIS7@?1??IsRunningUnderWebServer@@YAHXZ@4QB_WB;

	// Token: 0x04000342 RID: 834 RVA: 0x001F125C File Offset: 0x001EF45C
	internal static int ?bIsRunningUnderWebServer@?1??IsRunningUnderWebServer@@YAHXZ@4HA;

	// Token: 0x04000343 RID: 835 RVA: 0x001D1DF8 File Offset: 0x001CFFF8
	internal static int ?bFirstCheck@?1??IsRunningUnderWebServer@@YAHXZ@4HA;

	// Token: 0x04000344 RID: 836 RVA: 0x001F1258 File Offset: 0x001EF458
	internal static int ?bIsRunningUnderWindowsServer@?1??IsRunningUnderWindowsServer@@YAHXZ@4HA;

	// Token: 0x04000345 RID: 837 RVA: 0x001D1DF4 File Offset: 0x001CFFF4
	internal static int ?bFirstCheck@?1??IsRunningUnderWindowsServer@@YAHXZ@4HA;

	// Token: 0x04000346 RID: 838 RVA: 0x001D1B10 File Offset: 0x001CFD10
	internal static LTCriticalSection _myCriticalSection;

	// Token: 0x04000347 RID: 839 RVA: 0x001171C8 File Offset: 0x001157C8
	internal static method _myCriticalSection$initializer$;

	// Token: 0x04000348 RID: 840 RVA: 0x0011A180 File Offset: 0x00118780
	internal static $ArrayType$$$BY0BAA@$$CBE g_aOnTable;

	// Token: 0x04000349 RID: 841 RVA: 0x001F1254 File Offset: 0x001EF454
	internal static int ?lastday@?FM@??L_DupBitmapNewDim@@YAHPEAU_BITMAPHANDLE@@0IHHHI@Z@4HA;

	// Token: 0x0400034A RID: 842 RVA: 0x001F1250 File Offset: 0x001EF450
	internal static int ?lastmonth@?FM@??L_DupBitmapNewDim@@YAHPEAU_BITMAPHANDLE@@0IHHHI@Z@4HA;

	// Token: 0x0400034B RID: 843 RVA: 0x001F124C File Offset: 0x001EF44C
	internal static int ?lastyear@?FM@??L_DupBitmapNewDim@@YAHPEAU_BITMAPHANDLE@@0IHHHI@Z@4HA;

	// Token: 0x0400034C RID: 844 RVA: 0x001D2C78 File Offset: 0x001D0E78
	public static method __m2mep@??$L_ChrMemory@D@LT_Namespace@@$$FYAPEBDPEBDH_K@Z;

	// Token: 0x0400034D RID: 845 RVA: 0x001D2C68 File Offset: 0x001D0E68
	public static method __m2mep@??$L_SetMemory@U_OSVERSIONINFOEXW@@@LT_Namespace@@$$FYAXPEAU_OSVERSIONINFOEXW@@H_K@Z;

	// Token: 0x0400034E RID: 846 RVA: 0x001D2C58 File Offset: 0x001D0E58
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x90fa9cd7@@$$J0YAHXZ;

	// Token: 0x0400034F RID: 847 RVA: 0x00129038 File Offset: 0x00127638
	internal static $ArrayType$$$BY0M@$$CBD ??_C@_0M@NPJMEMOC@May?511?52015?$AA@;

	// Token: 0x04000350 RID: 848 RVA: 0x00129048 File Offset: 0x00127648
	internal static $ArrayType$$$BY08$$CBD ??_C@_08MEKALPBF@12?343?302?$AA@;

	// Token: 0x04000351 RID: 849 RVA: 0x00129058 File Offset: 0x00127658
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@EAKMDJDF@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?$KO?$AA?5?$AAf?$AAo?$AAr?$AA?5?$AA?4?$AAN?$AAE?$AAT?$AA?5?$AA?$CI?$AAx?$AA6?$AA4?$AA?$CJ?$AA?$AA?$AA?$AA@;

	// Token: 0x04000352 RID: 850 RVA: 0x001F07C0 File Offset: 0x001EE9C0
	internal static _VERSIONINFO L_global_version_info;

	// Token: 0x04000353 RID: 851 RVA: 0x001D2C48 File Offset: 0x001D0E48
	public static method __m2mep@??$L_SetMemory@U_VERSIONINFO@@@LT_Namespace@@$$FYAXPEAU_VERSIONINFO@@H_K@Z;

	// Token: 0x04000354 RID: 852 RVA: 0x001D2C38 File Offset: 0x001D0E38
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x7b6a6e0c@@$$J0YAHXZ;

	// Token: 0x04000355 RID: 853 RVA: 0x00129090 File Offset: 0x00127690
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@JFCCDHEI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAW?$AAa?$AAr?$AAp?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000356 RID: 854 RVA: 0x0011A130 File Offset: 0x00118730
	internal static $ArrayType$$$BY0EB@$$CBE uShift2Amount;

	// Token: 0x04000357 RID: 855 RVA: 0x001D2C28 File Offset: 0x001D0E28
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x9b9a81ca@@$$J0YAHXZ;

	// Token: 0x04000358 RID: 856 RVA: 0x001290D0 File Offset: 0x001276D0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@LAFPMNAG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAk?$AAr?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAW?$AAi?$AAn?$AAD?$AAi?$AAt?$AAh?$AA?4?$AAc@;

	// Token: 0x04000359 RID: 857 RVA: 0x001F1274 File Offset: 0x001EF474
	internal static int ?lastday@?OF@??L_StartDitheringExt@@YAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z@4HA;

	// Token: 0x0400035A RID: 858 RVA: 0x001F1270 File Offset: 0x001EF470
	internal static int ?lastmonth@?OF@??L_StartDitheringExt@@YAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z@4HA;

	// Token: 0x0400035B RID: 859 RVA: 0x001F126C File Offset: 0x001EF46C
	internal static int ?lastyear@?OF@??L_StartDitheringExt@@YAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z@4HA;

	// Token: 0x0400035C RID: 860 RVA: 0x0011A0F0 File Offset: 0x001186F0
	internal static $ArrayType$$$BY0EA@$$CBE ViewMatrix;

	// Token: 0x0400035D RID: 861 RVA: 0x0011A0B0 File Offset: 0x001186B0
	internal static $ArrayType$$$BY0EA@$$CBE PrintMatrix;

	// Token: 0x0400035E RID: 862 RVA: 0x001D2C18 File Offset: 0x001D0E18
	public static method __m2mep@??$L_SetMemory@U_DITHERDATA@@@LT_Namespace@@$$FYAXPEAU_DITHERDATA@@H_K@Z;

	// Token: 0x0400035F RID: 863 RVA: 0x001D2C08 File Offset: 0x001D0E08
	public static method __m2mep@??$L_CompareMemory@EUtagRGBQUAD@@@LT_Namespace@@$$FYAHPEBEPEBUtagRGBQUAD@@_K@Z;

	// Token: 0x04000360 RID: 864 RVA: 0x001D2BF8 File Offset: 0x001D0DF8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xac66d553@@$$J0YAHXZ;

	// Token: 0x04000361 RID: 865 RVA: 0x00117120 File Offset: 0x00115720
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000362 RID: 866 RVA: 0x001D102C File Offset: 0x001CF22C
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x04000363 RID: 867 RVA: 0x00116F18 File Offset: 0x00115518
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000364 RID: 868 RVA: 0x00117128 File Offset: 0x00115728
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000365 RID: 869 RVA: 0x001F12A8 File Offset: 0x001EF4A8
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000366 RID: 870 RVA: 0x00117138 File Offset: 0x00115738
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000367 RID: 871 RVA: 0x001F12B0 File Offset: 0x001EF4B0
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x04000368 RID: 872 RVA: 0x001D1028 File Offset: 0x001CF228
	public static volatile uint __native_dllmain_reason;

	// Token: 0x04000369 RID: 873 RVA: 0x001171F8 File Offset: 0x001157F8
	public static $ArrayType$$$BY01Q6AXXZ ??_7type_info@@6B@;

	// Token: 0x0400036A RID: 874 RVA: 0x001D3950 File Offset: 0x001D1B50
	public static nothrow_t nothrow;
}
