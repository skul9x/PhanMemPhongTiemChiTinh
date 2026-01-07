using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Leadtools.ImageProcessing.Utilities;
using Leadtools.Internal;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x0003FC90 File Offset: 0x0003F090
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0003FCAC File Offset: 0x0003F0AC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0003FCC4 File Offset: 0x0003F0C4
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0003FCDC File Offset: 0x0003F0DC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0003FCF8 File Offset: 0x0003F0F8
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

	// Token: 0x06000006 RID: 6 RVA: 0x0003FD60 File Offset: 0x0003F160
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0003FD80 File Offset: 0x0003F180
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		if (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.?A0x1386e2db.__xc_mp_a);
			if (ref <Module>.?A0x1386e2db.__xc_mp_a < ref <Module>.?A0x1386e2db.__xc_mp_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.?A0x1386e2db.__xc_mp_z))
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

	// Token: 0x06000008 RID: 8 RVA: 0x0003FDD4 File Offset: 0x0003F1D4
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

	// Token: 0x06000009 RID: 9 RVA: 0x0003FE54 File Offset: 0x0003F254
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

	// Token: 0x0600000A RID: 10 RVA: 0x0003FE90 File Offset: 0x0003F290
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0003FEA4 File Offset: 0x0003F2A4
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0004103C File Offset: 0x0004043C
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00041050 File Offset: 0x00040450
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00041064 File Offset: 0x00040464
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00041078 File Offset: 0x00040478
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0004108C File Offset: 0x0004048C
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000410A0 File Offset: 0x000404A0
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000410B4 File Offset: 0x000404B4
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00040090 File Offset: 0x0003F490
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xi_vt_a), (method*)(&<Module>.?A0x1386e2db.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000400C4 File Offset: 0x0003F4C4
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000400E4 File Offset: 0x0003F4E4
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

	// Token: 0x06000016 RID: 22 RVA: 0x00040180 File Offset: 0x0003F580
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during process initialization.\n");
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_m();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_mp_a), (method*)(&<Module>.?A0x1386e2db.__xc_mp_z));
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x000401C0 File Offset: 0x0003F5C0
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_ma_a), (method*)(&<Module>.?A0x1386e2db.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000401FC File Offset: 0x0003F5FC
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00040228 File Offset: 0x0003F628
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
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

	// Token: 0x0600001A RID: 26 RVA: 0x0003FEC0 File Offset: 0x0003F2C0
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0003FED4 File Offset: 0x0003F2D4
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

	// Token: 0x0600001C RID: 28 RVA: 0x0003FF10 File Offset: 0x0003F310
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

	// Token: 0x0600001D RID: 29 RVA: 0x0003FF48 File Offset: 0x0003F348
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

	// Token: 0x0600001E RID: 30 RVA: 0x0003FF84 File Offset: 0x0003F384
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

	// Token: 0x0600001F RID: 31 RVA: 0x00040330 File Offset: 0x0003F730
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

	// Token: 0x06000020 RID: 32 RVA: 0x00040420 File Offset: 0x0003F820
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

	// Token: 0x06000021 RID: 33 RVA: 0x000403EC File Offset: 0x0003F7EC
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00040408 File Offset: 0x0003F808
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0003FFF8 File Offset: 0x0003F3F8
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0004001C File Offset: 0x0003F41C
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00040044 File Offset: 0x0003F444
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0004006C File Offset: 0x0003F46C
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00040470 File Offset: 0x0003F870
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

	// Token: 0x06000028 RID: 40 RVA: 0x0004094C File Offset: 0x0003FD4C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x000404A0 File Offset: 0x0003F8A0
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

	// Token: 0x0600002A RID: 42 RVA: 0x000404F0 File Offset: 0x0003F8F0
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

	// Token: 0x0600002B RID: 43 RVA: 0x00040514 File Offset: 0x0003F914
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

	// Token: 0x0600002C RID: 44 RVA: 0x0004053C File Offset: 0x0003F93C
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00040968 File Offset: 0x0003FD68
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

	// Token: 0x0600002E RID: 46 RVA: 0x00040558 File Offset: 0x0003F958
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00040580 File Offset: 0x0003F980
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00040598 File Offset: 0x0003F998
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000031 RID: 49 RVA: 0x000405B0 File Offset: 0x0003F9B0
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

	// Token: 0x06000032 RID: 50 RVA: 0x000405D4 File Offset: 0x0003F9D4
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

	// Token: 0x06000033 RID: 51 RVA: 0x000409A0 File Offset: 0x0003FDA0
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00040558 File Offset: 0x0003F958
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000405F8 File Offset: 0x0003F9F8
	internal unsafe static int _atexit_helper(method func, ulong* __pexit_list_size, method** __ponexitend_e, method** __ponexitbegin_e)
	{
		method system.Void_u0020() = 0L;
		if (func == null)
		{
			return -1;
		}
		if (<Module>.?A0x27fb6efc.__global_lock() == 1)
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
				<Module>.?A0x27fb6efc.__global_unlock();
			}
			if (system.Void_u0020() != null)
			{
				return 0;
			}
		}
		return -1;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00040770 File Offset: 0x0003FB70
	internal unsafe static void _exit_callback()
	{
		if (<Module>.?A0x27fb6efc.__exit_list_size != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitbegin_m);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitend_m);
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
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitbegin_m);
						method* ptr7 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitend_m);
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
			<Module>.?A0x27fb6efc.__dealloc_global_lock();
		}
	}

	// Token: 0x06000037 RID: 55 RVA: 0x000409B8 File Offset: 0x0003FDB8
	[DebuggerStepThrough]
	internal static int _initatexit_m()
	{
		int result = 0;
		if (<Module>.?A0x27fb6efc.__alloc_global_lock() == 1)
		{
			<Module>.?A0x27fb6efc.__onexitbegin_m = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.?A0x27fb6efc.__onexitend_m = <Module>.?A0x27fb6efc.__onexitbegin_m;
			<Module>.?A0x27fb6efc.__exit_list_size = 32UL;
			result = 1;
		}
		return result;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00040A00 File Offset: 0x0003FE00
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0004081C File Offset: 0x0003FC1C
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0x27fb6efc.__exit_list_size, &<Module>.?A0x27fb6efc.__onexitend_m, &<Module>.?A0x27fb6efc.__onexitbegin_m);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00040A1C File Offset: 0x0003FE1C
	[DebuggerStepThrough]
	internal static int _initatexit_app_domain()
	{
		if (<Module>.?A0x27fb6efc.__alloc_global_lock() == 1)
		{
			<Module>.__onexitbegin_app_domain = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.__onexitend_app_domain = <Module>.__onexitbegin_app_domain;
			<Module>.__exit_list_size_app_domain = 32UL;
		}
		return 1;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00040844 File Offset: 0x0003FC44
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
				<Module>.?A0x27fb6efc.__dealloc_global_lock();
			}
		}
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00040A60 File Offset: 0x0003FE60
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00040924 File Offset: 0x0003FD24
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00040A7C File Offset: 0x0003FE7C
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

	// Token: 0x0600003F RID: 63 RVA: 0x00040AAC File Offset: 0x0003FEAC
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

	// Token: 0x06000040 RID: 64 RVA: 0x00040AD4 File Offset: 0x0003FED4
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00040B24 File Offset: 0x0003FF24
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

	// Token: 0x06000042 RID: 66 RVA: 0x00040AF8 File Offset: 0x0003FEF8
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00040B54 File Offset: 0x0003FF54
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

	// Token: 0x06000044 RID: 68 RVA: 0x00040B54 File Offset: 0x0003FF54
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

	// Token: 0x06000045 RID: 69 RVA: 0x00040B98 File Offset: 0x0003FF98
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

	// Token: 0x06000046 RID: 70 RVA: 0x00041024 File Offset: 0x00040424
	internal static void ??__E?A0xbf6eecf5@LT_NaN@@YMXXZ()
	{
		<Module>.?A0xbf6eecf5.LT_NaN = <Module>.?A0xbf6eecf5._mynan;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000014DC File Offset: 0x000008DC
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000014F0 File Offset: 0x000008F0
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00001504 File Offset: 0x00000904
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0000151C File Offset: 0x0000091C
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00001534 File Offset: 0x00000934
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x0000154C File Offset: 0x0000094C
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x0000157C File Offset: 0x0000097C
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00001594 File Offset: 0x00000994
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000015AC File Offset: 0x000009AC
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000015C4 File Offset: 0x000009C4
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000015DC File Offset: 0x000009DC
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000015F4 File Offset: 0x000009F4
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x0000160C File Offset: 0x00000A0C
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00001624 File Offset: 0x00000A24
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x0000163C File Offset: 0x00000A3C
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001654 File Offset: 0x00000A54
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x0000166C File Offset: 0x00000A6C
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00001684 File Offset: 0x00000A84
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x0000169C File Offset: 0x00000A9C
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000016B4 File Offset: 0x00000AB4
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000016C8 File Offset: 0x00000AC8
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000016DC File Offset: 0x00000ADC
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x000016F4 File Offset: 0x00000AF4
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00001708 File Offset: 0x00000B08
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x0000171C File Offset: 0x00000B1C
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00001738 File Offset: 0x00000B38
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001750 File Offset: 0x00000B50
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00001768 File Offset: 0x00000B68
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x0000177C File Offset: 0x00000B7C
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00001790 File Offset: 0x00000B90
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000017A4 File Offset: 0x00000BA4
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000017C0 File Offset: 0x00000BC0
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000017DC File Offset: 0x00000BDC
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000017F4 File Offset: 0x00000BF4
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x0000180C File Offset: 0x00000C0C
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00001824 File Offset: 0x00000C24
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x0000183C File Offset: 0x00000C3C
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001854 File Offset: 0x00000C54
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x0000186C File Offset: 0x00000C6C
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001884 File Offset: 0x00000C84
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000018A0 File Offset: 0x00000CA0
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000018B8 File Offset: 0x00000CB8
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000018D0 File Offset: 0x00000CD0
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000018F0 File Offset: 0x00000CF0
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00001910 File Offset: 0x00000D10
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00001928 File Offset: 0x00000D28
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00001940 File Offset: 0x00000D40
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001960 File Offset: 0x00000D60
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00001980 File Offset: 0x00000D80
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00001998 File Offset: 0x00000D98
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000019B0 File Offset: 0x00000DB0
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000019CC File Offset: 0x00000DCC
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000019E4 File Offset: 0x00000DE4
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000019FC File Offset: 0x00000DFC
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00001A14 File Offset: 0x00000E14
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001A2C File Offset: 0x00000E2C
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001A44 File Offset: 0x00000E44
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00001A5C File Offset: 0x00000E5C
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00001A8C File Offset: 0x00000E8C
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00001ABC File Offset: 0x00000EBC
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00001AD4 File Offset: 0x00000ED4
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00001AEC File Offset: 0x00000EEC
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00001B08 File Offset: 0x00000F08
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00001B20 File Offset: 0x00000F20
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00001B38 File Offset: 0x00000F38
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001B54 File Offset: 0x00000F54
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00001B70 File Offset: 0x00000F70
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00001B88 File Offset: 0x00000F88
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00001BA8 File Offset: 0x00000FA8
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00001BC0 File Offset: 0x00000FC0
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00001BD8 File Offset: 0x00000FD8
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00001BF0 File Offset: 0x00000FF0
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00001C1C File Offset: 0x0000101C
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00001C48 File Offset: 0x00001048
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00001C60 File Offset: 0x00001060
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00001C7C File Offset: 0x0000107C
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00001C98 File Offset: 0x00001098
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00001CB4 File Offset: 0x000010B4
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00001CD0 File Offset: 0x000010D0
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00001CF0 File Offset: 0x000010F0
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00001D10 File Offset: 0x00001110
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00001D30 File Offset: 0x00001130
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001D50 File Offset: 0x00001150
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001D68 File Offset: 0x00001168
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00001D80 File Offset: 0x00001180
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00001D98 File Offset: 0x00001198
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00001DB4 File Offset: 0x000011B4
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00001DD0 File Offset: 0x000011D0
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00001DE8 File Offset: 0x000011E8
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001E00 File Offset: 0x00001200
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00001E18 File Offset: 0x00001218
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001E30 File Offset: 0x00001230
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00001E48 File Offset: 0x00001248
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001E60 File Offset: 0x00001260
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00001E78 File Offset: 0x00001278
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001E90 File Offset: 0x00001290
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00001EA8 File Offset: 0x000012A8
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001EC0 File Offset: 0x000012C0
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00001ED8 File Offset: 0x000012D8
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001EF0 File Offset: 0x000012F0
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001F08 File Offset: 0x00001308
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00001F28 File Offset: 0x00001328
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001F44 File Offset: 0x00001344
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001F60 File Offset: 0x00001360
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001F78 File Offset: 0x00001378
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001F90 File Offset: 0x00001390
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001FB0 File Offset: 0x000013B0
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001FC4 File Offset: 0x000013C4
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001FD8 File Offset: 0x000013D8
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001FEC File Offset: 0x000013EC
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00002000 File Offset: 0x00001400
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00002018 File Offset: 0x00001418
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00002030 File Offset: 0x00001430
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00002048 File Offset: 0x00001448
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x0000205C File Offset: 0x0000145C
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00002070 File Offset: 0x00001470
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00002084 File Offset: 0x00001484
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00002098 File Offset: 0x00001498
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x000020AC File Offset: 0x000014AC
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x000020C0 File Offset: 0x000014C0
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x000020D4 File Offset: 0x000014D4
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x000020EC File Offset: 0x000014EC
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00002100 File Offset: 0x00001500
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00002114 File Offset: 0x00001514
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00002128 File Offset: 0x00001528
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00002144 File Offset: 0x00001544
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00002168 File Offset: 0x00001568
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00002180 File Offset: 0x00001580
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00002198 File Offset: 0x00001598
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x000021B0 File Offset: 0x000015B0
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x000021C4 File Offset: 0x000015C4
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x000021D8 File Offset: 0x000015D8
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x000021EC File Offset: 0x000015EC
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00002204 File Offset: 0x00001604
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0000221C File Offset: 0x0000161C
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00002234 File Offset: 0x00001634
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00002248 File Offset: 0x00001648
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x0000225C File Offset: 0x0000165C
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00002278 File Offset: 0x00001678
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00002290 File Offset: 0x00001690
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000022A8 File Offset: 0x000016A8
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000022BC File Offset: 0x000016BC
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x000022D0 File Offset: 0x000016D0
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000022E4 File Offset: 0x000016E4
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000022FC File Offset: 0x000016FC
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00002310 File Offset: 0x00001710
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00002324 File Offset: 0x00001724
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00002338 File Offset: 0x00001738
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x0000234C File Offset: 0x0000174C
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x0000236C File Offset: 0x0000176C
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00002380 File Offset: 0x00001780
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00002394 File Offset: 0x00001794
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000023A8 File Offset: 0x000017A8
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000023C0 File Offset: 0x000017C0
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000023D8 File Offset: 0x000017D8
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000023F0 File Offset: 0x000017F0
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00002404 File Offset: 0x00001804
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00002418 File Offset: 0x00001818
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x0000242C File Offset: 0x0000182C
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00002440 File Offset: 0x00001840
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00002454 File Offset: 0x00001854
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x0000246C File Offset: 0x0000186C
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002484 File Offset: 0x00001884
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x0000249C File Offset: 0x0000189C
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000024B4 File Offset: 0x000018B4
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000024CC File Offset: 0x000018CC
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000024E4 File Offset: 0x000018E4
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00002500 File Offset: 0x00001900
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002514 File Offset: 0x00001914
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x0000252C File Offset: 0x0000192C
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002544 File Offset: 0x00001944
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x0000255C File Offset: 0x0000195C
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002574 File Offset: 0x00001974
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x0000258C File Offset: 0x0000198C
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000025A4 File Offset: 0x000019A4
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000025BC File Offset: 0x000019BC
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000025D0 File Offset: 0x000019D0
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000025E8 File Offset: 0x000019E8
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00002600 File Offset: 0x00001A00
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00002618 File Offset: 0x00001A18
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00002630 File Offset: 0x00001A30
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000264C File Offset: 0x00001A4C
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002664 File Offset: 0x00001A64
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00002678 File Offset: 0x00001A78
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x0000268C File Offset: 0x00001A8C
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000026A0 File Offset: 0x00001AA0
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000026B8 File Offset: 0x00001AB8
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000026CC File Offset: 0x00001ACC
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000026E0 File Offset: 0x00001AE0
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000026F8 File Offset: 0x00001AF8
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0000271C File Offset: 0x00001B1C
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002740 File Offset: 0x00001B40
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002754 File Offset: 0x00001B54
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0000276C File Offset: 0x00001B6C
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00002780 File Offset: 0x00001B80
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00002798 File Offset: 0x00001B98
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x000027B0 File Offset: 0x00001BB0
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000027C4 File Offset: 0x00001BC4
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000027DC File Offset: 0x00001BDC
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000027F0 File Offset: 0x00001BF0
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00002804 File Offset: 0x00001C04
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00002818 File Offset: 0x00001C18
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0000282C File Offset: 0x00001C2C
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002840 File Offset: 0x00001C40
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00002858 File Offset: 0x00001C58
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0000286C File Offset: 0x00001C6C
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00002880 File Offset: 0x00001C80
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00002894 File Offset: 0x00001C94
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000028AC File Offset: 0x00001CAC
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000028C4 File Offset: 0x00001CC4
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000028DC File Offset: 0x00001CDC
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000028F0 File Offset: 0x00001CF0
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00002904 File Offset: 0x00001D04
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00002918 File Offset: 0x00001D18
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00002930 File Offset: 0x00001D30
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00002948 File Offset: 0x00001D48
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000295C File Offset: 0x00001D5C
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00002970 File Offset: 0x00001D70
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00002984 File Offset: 0x00001D84
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x000029A8 File Offset: 0x00001DA8
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000029C4 File Offset: 0x00001DC4
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x000029E4 File Offset: 0x00001DE4
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x000029FC File Offset: 0x00001DFC
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00002A14 File Offset: 0x00001E14
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002A34 File Offset: 0x00001E34
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00002A58 File Offset: 0x00001E58
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00002A80 File Offset: 0x00001E80
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00002AAC File Offset: 0x00001EAC
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00002AC4 File Offset: 0x00001EC4
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00002AD8 File Offset: 0x00001ED8
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00002AF0 File Offset: 0x00001EF0
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00002B08 File Offset: 0x00001F08
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00002B1C File Offset: 0x00001F1C
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002B34 File Offset: 0x00001F34
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002B4C File Offset: 0x00001F4C
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00002B68 File Offset: 0x00001F68
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00002B88 File Offset: 0x00001F88
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002BAC File Offset: 0x00001FAC
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00002BC0 File Offset: 0x00001FC0
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00002BD4 File Offset: 0x00001FD4
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00002BE8 File Offset: 0x00001FE8
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002BFC File Offset: 0x00001FFC
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002C14 File Offset: 0x00002014
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00002C28 File Offset: 0x00002028
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002C40 File Offset: 0x00002040
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002C54 File Offset: 0x00002054
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00002C68 File Offset: 0x00002068
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002C7C File Offset: 0x0000207C
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00002C94 File Offset: 0x00002094
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00002CAC File Offset: 0x000020AC
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00002CC0 File Offset: 0x000020C0
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00002CD8 File Offset: 0x000020D8
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00002CEC File Offset: 0x000020EC
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00002D00 File Offset: 0x00002100
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002D14 File Offset: 0x00002114
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002D2C File Offset: 0x0000212C
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002D40 File Offset: 0x00002140
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002D58 File Offset: 0x00002158
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002D70 File Offset: 0x00002170
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002D88 File Offset: 0x00002188
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002DA4 File Offset: 0x000021A4
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002DBC File Offset: 0x000021BC
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002DD0 File Offset: 0x000021D0
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00002DE8 File Offset: 0x000021E8
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002DFC File Offset: 0x000021FC
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002E14 File Offset: 0x00002214
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002E2C File Offset: 0x0000222C
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002E40 File Offset: 0x00002240
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00002E58 File Offset: 0x00002258
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002E74 File Offset: 0x00002274
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002E90 File Offset: 0x00002290
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002EA4 File Offset: 0x000022A4
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002EBC File Offset: 0x000022BC
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002ED4 File Offset: 0x000022D4
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002EE8 File Offset: 0x000022E8
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002EFC File Offset: 0x000022FC
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00002F14 File Offset: 0x00002314
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00002F2C File Offset: 0x0000232C
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002F44 File Offset: 0x00002344
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002F5C File Offset: 0x0000235C
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002F74 File Offset: 0x00002374
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002F90 File Offset: 0x00002390
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002FA8 File Offset: 0x000023A8
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002FC0 File Offset: 0x000023C0
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002FD8 File Offset: 0x000023D8
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002FF0 File Offset: 0x000023F0
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000300C File Offset: 0x0000240C
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00003020 File Offset: 0x00002420
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00003038 File Offset: 0x00002438
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00003050 File Offset: 0x00002450
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000306C File Offset: 0x0000246C
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00003084 File Offset: 0x00002484
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00003098 File Offset: 0x00002498
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x000030B0 File Offset: 0x000024B0
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x000030C4 File Offset: 0x000024C4
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x000030DC File Offset: 0x000024DC
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x000030F4 File Offset: 0x000024F4
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00003108 File Offset: 0x00002508
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00003120 File Offset: 0x00002520
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00003138 File Offset: 0x00002538
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00003150 File Offset: 0x00002550
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00003164 File Offset: 0x00002564
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00003178 File Offset: 0x00002578
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00003190 File Offset: 0x00002590
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x000031A4 File Offset: 0x000025A4
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x000031BC File Offset: 0x000025BC
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x000031D0 File Offset: 0x000025D0
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x000031E8 File Offset: 0x000025E8
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x000031FC File Offset: 0x000025FC
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00003214 File Offset: 0x00002614
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00003228 File Offset: 0x00002628
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000323C File Offset: 0x0000263C
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00003260 File Offset: 0x00002660
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00003278 File Offset: 0x00002678
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000328C File Offset: 0x0000268C
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x000032A4 File Offset: 0x000026A4
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x000032B8 File Offset: 0x000026B8
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x000032D0 File Offset: 0x000026D0
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x000032E8 File Offset: 0x000026E8
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x000032FC File Offset: 0x000026FC
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00003310 File Offset: 0x00002710
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000332C File Offset: 0x0000272C
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00003344 File Offset: 0x00002744
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00003364 File Offset: 0x00002764
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00003380 File Offset: 0x00002780
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00003394 File Offset: 0x00002794
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x000033A8 File Offset: 0x000027A8
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000033BC File Offset: 0x000027BC
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000033D8 File Offset: 0x000027D8
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x000033FC File Offset: 0x000027FC
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00003414 File Offset: 0x00002814
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000342C File Offset: 0x0000282C
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00003444 File Offset: 0x00002844
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000345C File Offset: 0x0000285C
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00003474 File Offset: 0x00002874
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000348C File Offset: 0x0000288C
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x000034A0 File Offset: 0x000028A0
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x000034B4 File Offset: 0x000028B4
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x000034CC File Offset: 0x000028CC
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x000034E0 File Offset: 0x000028E0
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x000034F4 File Offset: 0x000028F4
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000350C File Offset: 0x0000290C
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00003520 File Offset: 0x00002920
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003534 File Offset: 0x00002934
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00003548 File Offset: 0x00002948
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00003568 File Offset: 0x00002968
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00003580 File Offset: 0x00002980
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00003594 File Offset: 0x00002994
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000035A8 File Offset: 0x000029A8
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000035BC File Offset: 0x000029BC
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000035D0 File Offset: 0x000029D0
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000035E8 File Offset: 0x000029E8
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x00003600 File Offset: 0x00002A00
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x00003618 File Offset: 0x00002A18
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000362C File Offset: 0x00002A2C
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00003640 File Offset: 0x00002A40
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00003654 File Offset: 0x00002A54
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000366C File Offset: 0x00002A6C
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00003680 File Offset: 0x00002A80
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00003698 File Offset: 0x00002A98
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000036AC File Offset: 0x00002AAC
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000036C4 File Offset: 0x00002AC4
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000036EC File Offset: 0x00002AEC
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00003708 File Offset: 0x00002B08
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00003730 File Offset: 0x00002B30
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003744 File Offset: 0x00002B44
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00003758 File Offset: 0x00002B58
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00003770 File Offset: 0x00002B70
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000378C File Offset: 0x00002B8C
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x000037A0 File Offset: 0x00002BA0
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000037B4 File Offset: 0x00002BB4
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x000037C8 File Offset: 0x00002BC8
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x000037DC File Offset: 0x00002BDC
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000037F0 File Offset: 0x00002BF0
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00003808 File Offset: 0x00002C08
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00003820 File Offset: 0x00002C20
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00003834 File Offset: 0x00002C34
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000384C File Offset: 0x00002C4C
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00003860 File Offset: 0x00002C60
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00003878 File Offset: 0x00002C78
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00003890 File Offset: 0x00002C90
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000038A4 File Offset: 0x00002CA4
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000038B8 File Offset: 0x00002CB8
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000038D0 File Offset: 0x00002CD0
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000038E4 File Offset: 0x00002CE4
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x000038FC File Offset: 0x00002CFC
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00003914 File Offset: 0x00002D14
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000392C File Offset: 0x00002D2C
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00003940 File Offset: 0x00002D40
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00003958 File Offset: 0x00002D58
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00003978 File Offset: 0x00002D78
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00003990 File Offset: 0x00002D90
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x000039A4 File Offset: 0x00002DA4
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x000039C0 File Offset: 0x00002DC0
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x000039D8 File Offset: 0x00002DD8
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x000039F0 File Offset: 0x00002DF0
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00003A08 File Offset: 0x00002E08
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00003A1C File Offset: 0x00002E1C
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00003A34 File Offset: 0x00002E34
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00003A48 File Offset: 0x00002E48
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00003A60 File Offset: 0x00002E60
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00003A78 File Offset: 0x00002E78
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00003A90 File Offset: 0x00002E90
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00003AA8 File Offset: 0x00002EA8
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00003ABC File Offset: 0x00002EBC
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00003AD4 File Offset: 0x00002ED4
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00003AEC File Offset: 0x00002EEC
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00003B00 File Offset: 0x00002F00
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00003B14 File Offset: 0x00002F14
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003B2C File Offset: 0x00002F2C
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00003B40 File Offset: 0x00002F40
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00003B54 File Offset: 0x00002F54
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00003B68 File Offset: 0x00002F68
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00003B80 File Offset: 0x00002F80
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00003B98 File Offset: 0x00002F98
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00003BAC File Offset: 0x00002FAC
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00003BC4 File Offset: 0x00002FC4
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00003BDC File Offset: 0x00002FDC
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00003BF0 File Offset: 0x00002FF0
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00003C08 File Offset: 0x00003008
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00003C1C File Offset: 0x0000301C
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00003C30 File Offset: 0x00003030
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00003C44 File Offset: 0x00003044
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00003C58 File Offset: 0x00003058
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003C6C File Offset: 0x0000306C
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00003C80 File Offset: 0x00003080
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00003C94 File Offset: 0x00003094
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00003CA8 File Offset: 0x000030A8
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00003CC0 File Offset: 0x000030C0
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00003CDC File Offset: 0x000030DC
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00003D00 File Offset: 0x00003100
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00003D20 File Offset: 0x00003120
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003D44 File Offset: 0x00003144
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00003D60 File Offset: 0x00003160
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00003D7C File Offset: 0x0000317C
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00003DA0 File Offset: 0x000031A0
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00003DB4 File Offset: 0x000031B4
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00003DCC File Offset: 0x000031CC
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00003DE0 File Offset: 0x000031E0
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003DF4 File Offset: 0x000031F4
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00003E08 File Offset: 0x00003208
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003E1C File Offset: 0x0000321C
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003E30 File Offset: 0x00003230
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003E44 File Offset: 0x00003244
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003E5C File Offset: 0x0000325C
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003E74 File Offset: 0x00003274
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00003E90 File Offset: 0x00003290
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00003EAC File Offset: 0x000032AC
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00003ED4 File Offset: 0x000032D4
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003EFC File Offset: 0x000032FC
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00003F24 File Offset: 0x00003324
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00003F3C File Offset: 0x0000333C
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00003F50 File Offset: 0x00003350
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00003F6C File Offset: 0x0000336C
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00003F88 File Offset: 0x00003388
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00003FA0 File Offset: 0x000033A0
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00003FB4 File Offset: 0x000033B4
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00003FCC File Offset: 0x000033CC
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00003FE4 File Offset: 0x000033E4
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00003FFC File Offset: 0x000033FC
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00004014 File Offset: 0x00003414
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00004028 File Offset: 0x00003428
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000403C File Offset: 0x0000343C
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00004054 File Offset: 0x00003454
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000406C File Offset: 0x0000346C
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00004084 File Offset: 0x00003484
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000409C File Offset: 0x0000349C
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x000040B8 File Offset: 0x000034B8
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x000040DC File Offset: 0x000034DC
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x000040F4 File Offset: 0x000034F4
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000410C File Offset: 0x0000350C
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00004124 File Offset: 0x00003524
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00004140 File Offset: 0x00003540
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00004158 File Offset: 0x00003558
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00004170 File Offset: 0x00003570
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00004188 File Offset: 0x00003588
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x000041A4 File Offset: 0x000035A4
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x000041BC File Offset: 0x000035BC
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x000041D8 File Offset: 0x000035D8
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x000041F0 File Offset: 0x000035F0
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00004208 File Offset: 0x00003608
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00004220 File Offset: 0x00003620
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00004234 File Offset: 0x00003634
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00004248 File Offset: 0x00003648
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00004260 File Offset: 0x00003660
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00004278 File Offset: 0x00003678
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00004294 File Offset: 0x00003694
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x000042AC File Offset: 0x000036AC
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x000042C8 File Offset: 0x000036C8
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x000042DC File Offset: 0x000036DC
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x000042F0 File Offset: 0x000036F0
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00004308 File Offset: 0x00003708
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00004324 File Offset: 0x00003724
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0000433C File Offset: 0x0000373C
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00004358 File Offset: 0x00003758
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000436C File Offset: 0x0000376C
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00004380 File Offset: 0x00003780
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x000043A0 File Offset: 0x000037A0
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000043BC File Offset: 0x000037BC
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000043D8 File Offset: 0x000037D8
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000043F8 File Offset: 0x000037F8
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000440C File Offset: 0x0000380C
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00004420 File Offset: 0x00003820
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00004434 File Offset: 0x00003834
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000444C File Offset: 0x0000384C
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00004460 File Offset: 0x00003860
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000447C File Offset: 0x0000387C
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00004490 File Offset: 0x00003890
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x000044A4 File Offset: 0x000038A4
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x000044B8 File Offset: 0x000038B8
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x000044D4 File Offset: 0x000038D4
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000044EC File Offset: 0x000038EC
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00004500 File Offset: 0x00003900
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00004518 File Offset: 0x00003918
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000452C File Offset: 0x0000392C
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00004540 File Offset: 0x00003940
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00004558 File Offset: 0x00003958
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00004570 File Offset: 0x00003970
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00004588 File Offset: 0x00003988
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000459C File Offset: 0x0000399C
	internal unsafe static int L_ImageProcessInit(_BITMAPHANDLE* pBitmap, _IMAGEPROCESSDATA** pData, uint uFlags)
	{
		return LtImgUtlExports.L_ImageProcessInit((void*)pBitmap, (void**)pData, uFlags);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000045B4 File Offset: 0x000039B4
	internal unsafe static void L_ImageProcessSetOutputBits(_IMAGEPROCESSDATA* pProcData, int nNewLowBit, int nNewHighBit)
	{
		LtImgUtlExports.L_ImageProcessSetOutputBits((void*)pProcData, nNewLowBit, nNewHighBit);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x000045CC File Offset: 0x000039CC
	internal unsafe static int L_ImageProcessInitStatus(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessInitStatus((void*)pProcData);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x000045E0 File Offset: 0x000039E0
	internal unsafe static int L_IntContourFilterBitmap(_BITMAPHANDLE* pBitmap, short nThreshold, short nDeltaDirection, short nMaximumError, int nOption, uint uFlags)
	{
		return LtImgUtlExports.L_IntContourFilterBitmap((void*)pBitmap, nThreshold, nDeltaDirection, nMaximumError, nOption, uFlags);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x000045FC File Offset: 0x000039FC
	internal unsafe static int L_ImageProcessInitStatusExt(_IMAGEPROCESSDATA* pProcData, int nStart, int nStop)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusExt((void*)pProcData, nStart, nStop);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00004614 File Offset: 0x00003A14
	internal unsafe static int L_ImageProcessInitStatusRgn(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRgn((void*)pProcData);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00004628 File Offset: 0x00003A28
	internal unsafe static int L_ImageProcessInitStatusRgnExt(_IMAGEPROCESSDATA* pProcData, int nStart, int nStop)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRgnExt((void*)pProcData, nStart, nStop);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00004640 File Offset: 0x00003A40
	internal unsafe static int L_ImageProcessInitStatusRct(_IMAGEPROCESSDATA* pProcData, tagRECT* pRct)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRct((void*)pProcData, (void*)pRct);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00004654 File Offset: 0x00003A54
	internal unsafe static int L_ImageProcessInitStatusRctExt(_IMAGEPROCESSDATA* pProcData, int nStart, int nStop, tagRECT* pRct)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRctExt((void*)pProcData, nStart, nStop, (void*)pRct);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000466C File Offset: 0x00003A6C
	internal unsafe static int L_ImageProcessGet(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint* puScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessGet((void*)pProcData, pScan, uRow, pScanData, puScanDataCount);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00004684 File Offset: 0x00003A84
	internal unsafe static int L_ImageProcessPutReal(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount, int bInc)
	{
		return LtImgUtlExports.L_ImageProcessPutReal((void*)pProcData, pScan, uRow, pScanData, uScanDataCount, bInc);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x000046A0 File Offset: 0x00003AA0
	internal unsafe static int L_ImageProcessPut(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessPut((void*)pProcData, pScan, uRow, pScanData, uScanDataCount);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000046B8 File Offset: 0x00003AB8
	internal unsafe static int L_ImageProcessPutNoInc(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessPutNoInc((void*)pProcData, pScan, uRow, pScanData, uScanDataCount);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000046D0 File Offset: 0x00003AD0
	internal unsafe static int L_ImageProcessGetClipRect(_IMAGEPROCESSDATA* pProcData, tagRECT* pRect)
	{
		return LtImgUtlExports.L_ImageProcessGetClipRect((void*)pProcData, (void*)pRect);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000046E4 File Offset: 0x00003AE4
	internal unsafe static int L_ImageProcessNumComponents(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessNumComponents((void*)pProcData);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x000046F8 File Offset: 0x00003AF8
	internal unsafe static int L_ImageProcessBitsPerComponent(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessBitsPerComponent((void*)pProcData);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000470C File Offset: 0x00003B0C
	internal unsafe static uint L_ImageProcessGetScanSize(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessGetScanSize((void*)pProcData);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00004720 File Offset: 0x00003B20
	internal unsafe static byte* L_ImageProcessAllocScan(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessAllocScan((void*)pProcData);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00004734 File Offset: 0x00003B34
	internal unsafe static int L_ImageProcessTerm(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessTerm((void*)pProcData);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00004748 File Offset: 0x00003B48
	internal unsafe static uint* L_ImageProcessAllocClipScanData(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessAllocClipScanData((void*)pProcData);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000475C File Offset: 0x00003B5C
	internal unsafe static int L_ImageProcessUpdateStatus(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessUpdateStatus((void*)pProcData);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00004770 File Offset: 0x00003B70
	internal unsafe static int L_ImageProcessGet8Gray(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint* puScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessGet8Gray((void*)pProcData, pScan, uRow, pScanData, puScanDataCount);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00004788 File Offset: 0x00003B88
	internal unsafe static int L_ImageProcessPut8Gray(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessPut8Gray((void*)pProcData, pScan, uRow, pScanData, uScanDataCount);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x000047A0 File Offset: 0x00003BA0
	internal static int L_NoProcessingNeeded()
	{
		return LtImgUtlExports.L_NoProcessingNeeded();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x000047B4 File Offset: 0x00003BB4
	internal unsafe static int L_InitStatus(_STATUSDATA* pStatusData)
	{
		return LtImgUtlExports.L_InitStatus((void*)pStatusData);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x000047C8 File Offset: 0x00003BC8
	internal unsafe static int L_InitStatusStep(_STATUSDATA* pStatusData, int nStep)
	{
		return LtImgUtlExports.L_InitStatusStep((void*)pStatusData, nStep);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x000047DC File Offset: 0x00003BDC
	internal unsafe static int L_UpdateStatus(_STATUSDATA* pStatusData, int nNewPercent)
	{
		return LtImgUtlExports.L_UpdateStatus((void*)pStatusData, nNewPercent);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x000047F0 File Offset: 0x00003BF0
	internal unsafe static int GetMin8(uint* uHist)
	{
		return LtImgUtlExports.GetMin8(uHist);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00004804 File Offset: 0x00003C04
	internal unsafe static int GetMinFast8(uint* uHist, int nMin, int nNewMin, int bMin)
	{
		return LtImgUtlExports.GetMinFast8(uHist, nMin, nNewMin, bMin);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000481C File Offset: 0x00003C1C
	internal unsafe static void GetMin16(uint** uHist, int* nMinLow, int* nMinHigh)
	{
		LtImgUtlExports.GetMin16(uHist, nMinLow, nMinHigh);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00004834 File Offset: 0x00003C34
	internal unsafe static void GetMinFast16(uint** uHist, int nNewMinHi, int* nMinHigh, int* nMinLow, int bMin)
	{
		LtImgUtlExports.GetMinFast16(uHist, nNewMinHi, nMinHigh, nMinLow, bMin);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000484C File Offset: 0x00003C4C
	internal unsafe static int GetMax8(uint* uHist)
	{
		return LtImgUtlExports.GetMax8(uHist);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00004860 File Offset: 0x00003C60
	internal unsafe static int GetMaxFast8(uint* uHist, int nMax)
	{
		return LtImgUtlExports.GetMaxFast8(uHist, nMax);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00004874 File Offset: 0x00003C74
	internal unsafe static void GetMax16(uint** uHist, int* nMaxLow, int* nMaxHigh)
	{
		LtImgUtlExports.GetMax16(uHist, nMaxLow, nMaxHigh);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000488C File Offset: 0x00003C8C
	internal unsafe static void GetMaxFast16(uint** uHist, int nNewMaxHi, int* nMaxHigh, int* nMaxLow, int bMax)
	{
		LtImgUtlExports.GetMaxFast16(uHist, nNewMaxHi, nMaxHigh, nMaxLow, bMax);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x000048A4 File Offset: 0x00003CA4
	internal unsafe static void Dry_AsendScans(byte** pReadScan, byte** pAsendScan, int uAmplitude, int nScan3)
	{
		LtImgUtlExports.Dry_AsendScans(pReadScan, pAsendScan, uAmplitude, nScan3);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x000048BC File Offset: 0x00003CBC
	internal unsafe static int L_IntAverageFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim)
	{
		return LtImgUtlExports.L_IntAverageFilterBitmap((void*)pBitmap, uDim);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000048D0 File Offset: 0x00003CD0
	internal unsafe static int L_IntColorSeparateBitmap(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE** ppBitmap, uint uStructSize, uint ulFlags)
	{
		return LtImgUtlExports.L_IntColorSeparateBitmap((void*)pBitmap, (void**)ppBitmap, uStructSize, ulFlags);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x000048E8 File Offset: 0x00003CE8
	internal unsafe static int L_IntGetMinMaxVal(_BITMAPHANDLE* pBitmap, int* pMinVal, int* pMaxVal)
	{
		return LtImgUtlExports.L_IntGetMinMaxVal((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00004900 File Offset: 0x00003D00
	internal unsafe static void AsendScans(byte** pReadScan, byte** pAsendScan, int uAmplitude, int nScan3)
	{
		LtImgUtlExports.AsendScans(pReadScan, pAsendScan, uAmplitude, nScan3);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00004918 File Offset: 0x00003D18
	internal unsafe static int L_IntChangeBitmapIntensity(_BITMAPHANDLE* pBitmap, int nBright)
	{
		return LtImgUtlExports.L_IntChangeBitmapIntensity((void*)pBitmap, nBright);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0000492C File Offset: 0x00003D2C
	internal unsafe static void GetFillColor(byte* pColor, uint crFill, int nBitsPerCmp, int nMaxCmp)
	{
		LtImgUtlExports.GetFillColor(pColor, crFill, nBitsPerCmp, nMaxCmp);
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00004944 File Offset: 0x00003D44
	internal unsafe static int L_IntInvertBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtImgUtlExports.L_IntInvertBitmap((void*)pBitmap);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00004958 File Offset: 0x00003D58
	internal unsafe static int L_IntGetBitmapHistogram(_BITMAPHANDLE* pBitmap, ulong* pHisto, uint uHistoLen, uint uChannel, int nStatusStart, int nStatusEnd)
	{
		return LtImgUtlExports.L_IntGetBitmapHistogram((void*)pBitmap, pHisto, uHistoLen, uChannel, nStatusStart, nStatusEnd);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00004974 File Offset: 0x00003D74
	internal unsafe static int LUTBitmapHistogram(_BITMAPHANDLE* pBitmap, ulong* pHist, uint uSize, uint* puNewSize, uint uChannel)
	{
		return LtImgUtlExports.LUTBitmapHistogram((void*)pBitmap, pHist, uSize, puNewSize, uChannel);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x0000498C File Offset: 0x00003D8C
	internal unsafe static void InitAlisMask(_ALISDATA** pAlisMask)
	{
		LtImgUtlExports.InitAlisMask((void**)pAlisMask);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x000049A0 File Offset: 0x00003DA0
	internal unsafe static int L_IntAddBitmapNoise(_BITMAPHANDLE* pBitmap, uint uRange, uint uChannel)
	{
		return LtImgUtlExports.L_IntAddBitmapNoise((void*)pBitmap, uRange, uChannel);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x000049B8 File Offset: 0x00003DB8
	internal unsafe static int L_IntGaussianFilterBitmap(_BITMAPHANDLE* pBitmap, int nRadius)
	{
		return LtImgUtlExports.L_IntGaussianFilterBitmap((void*)pBitmap, nRadius);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x000049CC File Offset: 0x00003DCC
	internal unsafe static void GetHistogram8(byte** paComponent, int nPixelPos, uint* uHist, int nPreDim, int nPostDim, uint uDim, uint uDim2, int nWidth, int nCmp, int nMaxCmp)
	{
		LtImgUtlExports.GetHistogram8(paComponent, nPixelPos, uHist, nPreDim, nPostDim, uDim, uDim2, nWidth, nCmp, nMaxCmp);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x000049F0 File Offset: 0x00003DF0
	internal unsafe static void GetHistoGray16(byte** paComponent, int nPixelPos, uint** histogray, int nPreDim, int nPostDim, int uDim, int uDim2, int nWidth, int nCmp, int nMaxCmp)
	{
		LtImgUtlExports.GetHistoGray16(paComponent, nPixelPos, histogray, nPreDim, nPostDim, uDim, uDim2, nWidth, nCmp, nMaxCmp);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00004A14 File Offset: 0x00003E14
	internal unsafe static int L_IntCombineBitmap(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlag)
	{
		return LtImgUtlExports.L_IntCombineBitmap((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlag);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00004A34 File Offset: 0x00003E34
	internal unsafe static void GetRowRad(double* pRowRad, double* pWavHorz, int nWidth, int uAmplt)
	{
		LtImgUtlExports.GetRowRad(pRowRad, pWavHorz, nWidth, uAmplt);
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00004A4C File Offset: 0x00003E4C
	internal unsafe static int L_FreeHandLightBitmap(_BITMAPHANDLE* pBitmap, _LIGHTPARAMS* pLightParams)
	{
		return LtImgUtlExports.L_FreeHandLightBitmap((void*)pBitmap, (void*)pLightParams);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00004A60 File Offset: 0x00003E60
	internal unsafe static int L_TrigLightBitmap(_BITMAPHANDLE* pBitmap, _LIGHTPARAMS* pLightParams)
	{
		return LtImgUtlExports.L_TrigLightBitmap((void*)pBitmap, (void*)pLightParams);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00004A74 File Offset: 0x00003E74
	internal unsafe static int L_LinearLightBitmap(_BITMAPHANDLE* pBitmap, _LIGHTPARAMS* pLightParams)
	{
		return LtImgUtlExports.L_LinearLightBitmap((void*)pBitmap, (void*)pLightParams);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00004A88 File Offset: 0x00003E88
	internal unsafe static int CreateMask(ushort* pGusMask, double dSigma)
	{
		return LtImgUtlExports.CreateMask(pGusMask, dSigma);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00004A9C File Offset: 0x00003E9C
	internal unsafe static void RGB_YUV(byte* pRGB_Buff, short* pYUV_Buff, int nWidth)
	{
		LtImgUtlExports.RGB_YUV(pRGB_Buff, pYUV_Buff, nWidth);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00004AB4 File Offset: 0x00003EB4
	internal unsafe static void YUV_RGB(byte* pRGB_Buff, short* pYUV_Buff, int nWidth)
	{
		LtImgUtlExports.YUV_RGB(pRGB_Buff, pYUV_Buff, nWidth);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00004ACC File Offset: 0x00003ECC
	internal unsafe static int SBK_IncStatus(void* pProcData, int nInc)
	{
		return LtImgUtlExports.SBK_IncStatus(pProcData, nInc);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00004AE0 File Offset: 0x00003EE0
	internal unsafe static int L_IntMaxFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim)
	{
		return LtImgUtlExports.L_IntMaxFilterBitmap((void*)pBitmap, uDim);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00004AF4 File Offset: 0x00003EF4
	internal unsafe static int L_IntMinFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim)
	{
		return LtImgUtlExports.L_IntMinFilterBitmap((void*)pBitmap, uDim);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00004B08 File Offset: 0x00003F08
	internal unsafe static int GetLine(void* pProcData, byte* pInScan, int Width, int y, int nMaxCmp, int nBitsPerCmp)
	{
		return LtImgUtlExports.GetLine(pProcData, pInScan, Width, y, nMaxCmp, nBitsPerCmp);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00004B24 File Offset: 0x00003F24
	internal unsafe static int L_IntIntensityDetectBitmap(_BITMAPHANDLE* pBitmap, ulong uLow, ulong uHigh, uint crInColor, uint crOutColor, uint uChannel)
	{
		return LtImgUtlExports.L_IntIntensityDetectBitmap((void*)pBitmap, uLow, uHigh, crInColor, crOutColor, uChannel);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00004B40 File Offset: 0x00003F40
	internal unsafe static int L_IntColorLevelBitmap(_BITMAPHANDLE* pBitmap, _LVLCLR* pLvlClr, uint uFlags)
	{
		return LtImgUtlExports.L_IntColorLevelBitmap((void*)pBitmap, (void*)pLvlClr, uFlags);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00004B58 File Offset: 0x00003F58
	internal unsafe static int L_IntEdgeDetectEffectBitmap(_BITMAPHANDLE* pBitmap, uint uLevel, uint uThreshold, uint uFlags)
	{
		return LtImgUtlExports.L_IntEdgeDetectEffectBitmap((void*)pBitmap, uLevel, uThreshold, uFlags);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00004B70 File Offset: 0x00003F70
	internal unsafe static int AutoColorLevelBitmap(_BITMAPHANDLE* pBitmap, _LVLCLR* pLvlClr, uint uBlackClip, uint uWhiteClip, uint uFlag, int nStatusStart, int nStatusEnd)
	{
		return LtImgUtlExports.AutoColorLevelBitmap((void*)pBitmap, (void*)pLvlClr, uBlackClip, uWhiteClip, uFlag, nStatusStart, nStatusEnd);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00004B8C File Offset: 0x00003F8C
	internal unsafe static int L_Internal_SkeletonBitmap(_BITMAPHANDLE* pBitmap, uint uThreshold)
	{
		return LtImgUtlExports.L_Internal_SkeletonBitmap((void*)pBitmap, uThreshold);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00004BA0 File Offset: 0x00003FA0
	internal unsafe static int L_IntHolesRemovalBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtImgUtlExports.L_IntHolesRemovalBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00004BB4 File Offset: 0x00003FB4
	internal unsafe static int L_IntLightControlBitmap(_BITMAPHANDLE* pBitmap, uint* puLowerAvr, uint* puAvrage, uint* puUpperAvr, uint uFlag)
	{
		return LtImgUtlExports.L_IntLightControlBitmap((void*)pBitmap, puLowerAvr, puAvrage, puUpperAvr, uFlag);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00004BCC File Offset: 0x00003FCC
	internal unsafe static int L_IntGrayScaleBitmapExt(_BITMAPHANDLE* pBitmap, int nRedFact, int nGreenFact, int nBlueFact)
	{
		return LtImgUtlExports.L_IntGrayScaleBitmapExt((void*)pBitmap, nRedFact, nGreenFact, nBlueFact);
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00004BE4 File Offset: 0x00003FE4
	internal unsafe static int L_IntGetObjectInfo(_BITMAPHANDLE* pBitmap, uint* puX, uint* puY, int* pnAngle, uint* puRoundness, int bWeighted)
	{
		return LtImgUtlExports.L_IntGetObjectInfo((void*)pBitmap, puX, puY, pnAngle, puRoundness, bWeighted);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00004C00 File Offset: 0x00004000
	internal unsafe static int ApplyGaussianFilter(_BITMAPHANDLE* pBitmap, int nRadius, uint uColorType, int nStart, int nStop)
	{
		return LtImgUtlExports.ApplyGaussianFilter((void*)pBitmap, nRadius, uColorType, nStart, nStop);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00004C18 File Offset: 0x00004018
	internal unsafe static int L_IntAutoColorLevelBitmap(_BITMAPHANDLE* pBitmap, _LVLCLR* pLvlClr, uint uBlackClip, uint uWhiteClip, uint uFlags)
	{
		return LtImgUtlExports.L_IntAutoColorLevelBitmap((void*)pBitmap, (void*)pLvlClr, uBlackClip, uWhiteClip, uFlags);
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00004C30 File Offset: 0x00004030
	internal unsafe static int AllocRemapTable(_BITMAPHANDLE* pBitmap, uint** ppLUT, uint* puLUTLength)
	{
		return LtImgUtlExports.AllocRemapTable((void*)pBitmap, ppLUT, puLUTLength);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00004C48 File Offset: 0x00004048
	internal unsafe static void ConvertToSignedLut(uint* pLUT, uint uLUTLength)
	{
		LtImgUtlExports.ConvertToSignedLut(pLUT, uLUTLength);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00004C5C File Offset: 0x0000405C
	internal unsafe static int GetBitmapHistogram(_BITMAPHANDLE* pBitmap, ulong* pHisto, uint uChannel, int nStatusStart, int nStatusStop)
	{
		return LtImgUtlExports.GetBitmapHistogram((void*)pBitmap, pHisto, uChannel, nStatusStart, nStatusStop);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00004C74 File Offset: 0x00004074
	internal unsafe static int L_IntRemapBitmapIntensity(_BITMAPHANDLE* pBitmap, int* pLUT, uint uLUTLen, uint uChannel, int nStatusStart, int nStatusEnd)
	{
		return LtImgUtlExports.L_IntRemapBitmapIntensity((void*)pBitmap, pLUT, uLUTLen, uChannel, nStatusStart, nStatusEnd);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00004C90 File Offset: 0x00004090
	internal unsafe static void RemapInterval(int minsrc, int maxsrc, int mindest, int maxdest, uint* ppal)
	{
		LtImgUtlExports.RemapInterval(minsrc, maxsrc, mindest, maxdest, ppal);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00004CA8 File Offset: 0x000040A8
	internal unsafe static int GetAttrib16(_BITMAPHANDLE* pBitmap, int nMaxCmp, int nBitsPerCmp, int* nShift)
	{
		return LtImgUtlExports.GetAttrib16((void*)pBitmap, nMaxCmp, nBitsPerCmp, nShift);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00004CC0 File Offset: 0x000040C0
	internal unsafe static int GaussianFilterBitmap(_BITMAPHANDLE* pBitmap, int nRadius, uint uColorType, int nDiv)
	{
		return LtImgUtlExports.GaussianFilterBitmap((void*)pBitmap, nRadius, uColorType, nDiv);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00004CD8 File Offset: 0x000040D8
	internal unsafe static int L_ConvertBitmapSignedToUnsigned2(_BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtImgUtlExports.L_ConvertBitmapSignedToUnsigned2((void*)pBitmap, uFlags);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00004CEC File Offset: 0x000040EC
	internal unsafe static int RemapBitmapIntensity(_BITMAPHANDLE* pBitmap, uint* pLUT, uint uChannel, int nStatusStart, int nStatusStop)
	{
		return LtImgUtlExports.RemapBitmapIntensity((void*)pBitmap, pLUT, uChannel, nStatusStart, nStatusStop);
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00004D04 File Offset: 0x00004104
	internal unsafe static void FillRange(uint* pLUT, uint uMinIndex, uint uMaxIndex, uint uMinVal, uint uMaxVal)
	{
		LtImgUtlExports.FillRange(pLUT, uMinIndex, uMaxIndex, uMinVal, uMaxVal);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00004D1C File Offset: 0x0000411C
	internal unsafe static uint GetRemapLength(_BITMAPHANDLE* pBitmap)
	{
		return LtImgUtlExports.GetRemapLength((void*)pBitmap);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00004D30 File Offset: 0x00004130
	internal unsafe static uint L_IntGetUserLookUpTable(uint* pLookupTable, uint uLookupLen, tagPOINT* apUserPoint, uint uUserPointCount, uint* puPointCount)
	{
		return LtImgUtlExports.L_IntGetUserLookUpTable(pLookupTable, uLookupLen, apUserPoint, uUserPointCount, puPointCount);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00004D48 File Offset: 0x00004148
	internal unsafe static uint L_IntGetFunctionalLookupTable(int* pLookupTable, uint uLookupLen, int nStart, int nEnd, int nFactor, uint uFlags)
	{
		return LtImgUtlExports.L_IntGetFunctionalLookupTable(pLookupTable, uLookupLen, nStart, nEnd, nFactor, uFlags);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00004D64 File Offset: 0x00004164
	internal unsafe static uint DuplicatEdgePnt(tagPOINT* apControl, uint UserPointCount)
	{
		return LtImgUtlExports.DuplicatEdgePnt(apControl, UserPointCount);
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00004D78 File Offset: 0x00004178
	internal unsafe static uint CopyPntArray(tagPOINT* apControl, tagPOINT* apUserPoint, uint UserPointCount)
	{
		return LtImgUtlExports.CopyPntArray(apControl, apUserPoint, UserPointCount);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00004D90 File Offset: 0x00004190
	internal unsafe static uint SortUserPnt(tagPOINT* apControl, int left, int right)
	{
		return LtImgUtlExports.SortUserPnt(apControl, left, right);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00004DA8 File Offset: 0x000041A8
	internal unsafe static int L_IntConvertBitmapUnsignedToSigned(_BITMAPHANDLE* pBitmap, uint uFlag, int bUseProgress)
	{
		return LtImgUtlExports.L_IntConvertBitmapUnsignedToSigned(pBitmap, uFlag, bUseProgress);
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00004DC0 File Offset: 0x000041C0
	internal unsafe static int L_IntConvertBitmapSignedToUnsigned(_BITMAPHANDLE* pBitmap, uint uShift, int bUseProgress)
	{
		return LtImgUtlExports.L_IntConvertBitmapSignedToUnsigned(pBitmap, uShift, bUseProgress);
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00004DD8 File Offset: 0x000041D8
	internal unsafe static int L_IntEdgeDetectorBitmap(_BITMAPHANDLE* pBitmap, int nThreshold, uint uFilter)
	{
		return LtImgUtlExports.L_IntEdgeDetectorBitmap(pBitmap, nThreshold, uFilter);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00004DF0 File Offset: 0x000041F0
	internal unsafe static int L_IntGetLinearVOILUT(_BITMAPHANDLE* pBitmap, double* pCenter, double* pWidth)
	{
		return LtImgUtlExports.L_IntGetLinearVOILUT(pBitmap, pCenter, pWidth);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00004E08 File Offset: 0x00004208
	internal unsafe static int L_IntMotionBlurBitmap(_BITMAPHANDLE* pBitmap, uint uDim, int nAngle, int bUnidirectional)
	{
		return LtImgUtlExports.L_IntMotionBlurBitmap((void*)pBitmap, uDim, nAngle, bUnidirectional);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00004E20 File Offset: 0x00004220
	internal unsafe static int L_IntMultiplyBitmap(_BITMAPHANDLE* pBitmap, uint uFactor)
	{
		return LtImgUtlExports.L_IntMultiplyBitmap((void*)pBitmap, uFactor);
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00004E34 File Offset: 0x00004234
	internal unsafe static int L_IntUserFilterBitmap(_BITMAPHANDLE* pBitmap, _USERFLT* pFilter)
	{
		return LtImgUtlExports.L_IntUserFilterBitmap((void*)pBitmap, (void*)pFilter);
	}

	// Token: 0x060002AF RID: 687 RVA: 0x00004E48 File Offset: 0x00004248
	internal unsafe static int L_IntGammaCorrectBitmap(_BITMAPHANDLE* pBitmap, uint uGamma, uint uFlags)
	{
		return LtImgUtlExports.L_IntGammaCorrectBitmap(pBitmap, uGamma, uFlags);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x00004E60 File Offset: 0x00004260
	internal unsafe static int L_IntUnsharpMaskBitmap(_BITMAPHANDLE* pBitmap, int nAmount, int nRadius, int nThreshold, uint uColorType)
	{
		return LtImgUtlExports.L_IntUnsharpMaskBitmap(pBitmap, nAmount, nRadius, nThreshold, uColorType);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00004E78 File Offset: 0x00004278
	internal unsafe static int L_IntAdaptiveContrastBitmap(_BITMAPHANDLE* pBitmap, uint uDim, uint uAmount, uint uFlag)
	{
		return LtImgUtlExports.L_IntAdaptiveContrastBitmap(pBitmap, uDim, uAmount, uFlag);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00004E90 File Offset: 0x00004290
	internal unsafe static int L_IntGetRgnContourPoints(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT** ppPoints, uint* puSize, uint uFlag)
	{
		return LtImgUtlExports.L_IntGetRgnContourPoints(pBitmap, pXForm, ppPoints, puSize, uFlag);
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00004EA8 File Offset: 0x000042A8
	internal unsafe static int L_IntResizeBitmapRgn(_BITMAPHANDLE* pBitmap, uint uInflate, uint uFlag, int bAsFrame)
	{
		return LtImgUtlExports.L_IntResizeBitmapRgn(pBitmap, uInflate, uFlag, bAsFrame);
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00004EC0 File Offset: 0x000042C0
	internal unsafe static int L_IntContBrightIntBitmap(_BITMAPHANDLE* pBitmap, int nContrast, int nBrightness, int nIntensity, uint uFlags)
	{
		return LtImgUtlExports.L_IntContBrightIntBitmap(pBitmap, nContrast, nBrightness, nIntensity, uFlags);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00004ED8 File Offset: 0x000042D8
	internal unsafe static int L_IntShiftBitmapData(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uSrcLowBit, uint uSrcHighBit, uint uDstLowBit, uint uDstBitsPerPixel)
	{
		return LtImgUtlExports.L_IntShiftBitmapData(pDstBitmap, pSrcBitmap, uSrcLowBit, uSrcHighBit, uDstLowBit, uDstBitsPerPixel);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static _HSIDATA* NewArray<struct\u0020_HSIDATA>(int line, char* fileName, _HSIDATA* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<struct\u0020_HSIDATA>(int line, char* fileName, _HSIDATA* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00007454 File Offset: 0x00006854
	internal unsafe static _BITMAPHANDLE* NewSingle<struct\u0020_BITMAPHANDLE>(int line, char* fileName, _BITMAPHANDLE* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060002BA RID: 698 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static _BITMAPHANDLE** NewArray<struct\u0020_BITMAPHANDLE\u0020*>(int line, char* fileName, _BITMAPHANDLE** p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00007470 File Offset: 0x00006870
	internal unsafe static void DeleteSingle<struct\u0020_BITMAPHANDLE>(int line, char* fileName, _BITMAPHANDLE* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<struct\u0020_BITMAPHANDLE\u0020*>(int line, char* fileName, _BITMAPHANDLE** p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static _COLORREPLACE* NewArray<struct\u0020_COLORREPLACE>(int line, char* fileName, _COLORREPLACE* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<struct\u0020_COLORREPLACE>(int line, char* fileName, _COLORREPLACE* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static _COMPDATA* NewArray<struct\u0020_COMPDATA>(int line, char* fileName, _COMPDATA* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<struct\u0020_COMPDATA>(int line, char* fileName, _COMPDATA* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static uint* NewArray<unsigned\u0020long>(int line, char* fileName, uint* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static tagRGBQUAD** NewArray<struct\u0020tagRGBQUAD\u0020*>(int line, char* fileName, tagRGBQUAD** p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<unsigned\u0020long>(int line, char* fileName, uint* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x000078AC File Offset: 0x00006CAC
	internal unsafe static tagRGBQUAD* NewArray<struct\u0020tagRGBQUAD>(int line, char* fileName, tagRGBQUAD* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<struct\u0020tagRGBQUAD>(int line, char* fileName, tagRGBQUAD* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00008C44 File Offset: 0x00008044
	internal unsafe static void DeleteArray<struct\u0020tagRGBQUAD\u0020*>(int line, char* fileName, tagRGBQUAD** p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x000095D0 File Offset: 0x000089D0
	internal unsafe static void MyGlobalFreePtr(void* ptr)
	{
		void* ptr2 = <Module>.GlobalHandle((void*)ptr);
		<Module>.GlobalUnlock(ptr2);
		<Module>.GlobalFree(ptr2);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0003F524 File Offset: 0x0003E924
	internal unsafe static void L_CopyMemory<int,int>(int* dest, int* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0003F524 File Offset: 0x0003E924
	internal unsafe static void L_CopyMemory<void,unsigned\u0020char>(void* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<unsigned\u0020int>(uint* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<struct\u0020tagCLRMAPDATAINT>(tagCLRMAPDATAINT* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0003F524 File Offset: 0x0003E924
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0003F524 File Offset: 0x0003E924
	internal unsafe static void L_CopyMemory<struct\u0020_HSIDATA,struct\u0020_HSIDATA>(_HSIDATA* dest, _HSIDATA* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00030B68 File Offset: 0x0002FF68
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<unsigned\u0020char\u0020*>(byte** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<int>(int* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00030B68 File Offset: 0x0002FF68
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x0003F524 File Offset: 0x0003E924
	internal unsafe static void L_CopyMemory<unsigned\u0020__int64,unsigned\u0020__int64>(ulong* dest, ulong* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00030B68 File Offset: 0x0002FF68
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<struct\u0020tagScanBitmap>(tagScanBitmap* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00030B68 File Offset: 0x0002FF68
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00030B68 File Offset: 0x0002FF68
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00001564 File Offset: 0x00000964
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x0003F524 File Offset: 0x0003E924
	internal unsafe static void L_CopyMemory<struct\u0020_SELCLR,struct\u0020_SELCLR>(_SELCLR* dest, _SELCLR* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x0003FD50 File Offset: 0x0003F150
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x060002DA RID: 730 RVA: 0x0003FBB0 File Offset: 0x0003EFB0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x060002DB RID: 731 RVA: 0x0003FBC4 File Offset: 0x0003EFC4
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x060002DC RID: 732 RVA: 0x00040BE0 File Offset: 0x0003FFE0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x060002DD RID: 733 RVA: 0x00040C8C File Offset: 0x0004008C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x060002DE RID: 734 RVA: 0x00040C7A File Offset: 0x0004007A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x060002DF RID: 735 RVA: 0x00040C86 File Offset: 0x00040086
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x060002E0 RID: 736 RVA: 0x00040C74 File Offset: 0x00040074
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x060002E1 RID: 737 RVA: 0x00040C80 File Offset: 0x00040080
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x060002E2 RID: 738 RVA: 0x00040C6E File Offset: 0x0004006E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x060002E3 RID: 739 RVA: 0x00040C56 File Offset: 0x00040056
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x060002E4 RID: 740 RVA: 0x0003FAC4 File Offset: 0x0003EEC4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x060002E5 RID: 741 RVA: 0x0003FBAA File Offset: 0x0003EFAA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x060002E6 RID: 742 RVA: 0x0003FBA4 File Offset: 0x0003EFA4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x060002E7 RID: 743 RVA: 0x00040C5C File Offset: 0x0004005C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x060002E8 RID: 744 RVA: 0x00040C2A File Offset: 0x0004002A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x060002E9 RID: 745 RVA: 0x00040C24 File Offset: 0x00040024
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* new[](ulong, nothrow_t*);

	// Token: 0x060002EA RID: 746 RVA: 0x00040C50 File Offset: 0x00040050
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete(void*);

	// Token: 0x060002EB RID: 747 RVA: 0x00040C30 File Offset: 0x00040030
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* @new(ulong, nothrow_t*);

	// Token: 0x060002EC RID: 748 RVA: 0x00040C10 File Offset: 0x00040010
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalFree(void*);

	// Token: 0x060002ED RID: 749 RVA: 0x00040C0A File Offset: 0x0004000A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GlobalUnlock(void*);

	// Token: 0x060002EE RID: 750 RVA: 0x00040C04 File Offset: 0x00040004
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalHandle(void*);

	// Token: 0x060002EF RID: 751 RVA: 0x0000AA40 File Offset: 0x00009E40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AdaptiveContrastBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x060002F0 RID: 752 RVA: 0x0000CCF0 File Offset: 0x0000C0F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AddBitmaps(_BITMAPHANDLE*, uint, HBITMAPLIST__*, uint);

	// Token: 0x060002F1 RID: 753 RVA: 0x0000CE40 File Offset: 0x0000C240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AddWeightedBitmaps(_BITMAPHANDLE*, uint, HBITMAPLIST__*, uint*, uint);

	// Token: 0x060002F2 RID: 754 RVA: 0x00040C1C File Offset: 0x0004001C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetRect(tagRECT*, int, int, int, int);

	// Token: 0x060002F3 RID: 755 RVA: 0x0000D3D0 File Offset: 0x0000C7D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AdjustBitmapTint(_BITMAPHANDLE*, int, int, uint);

	// Token: 0x060002F4 RID: 756 RVA: 0x0000DA90 File Offset: 0x0000CE90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AutoBinaryBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x060002F5 RID: 757 RVA: 0x0000F100 File Offset: 0x0000E500
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorIntensityBalance(_BITMAPHANDLE*, _BALANCEDATA*, _BALANCEDATA*, _BALANCEDATA*, int, uint);

	// Token: 0x060002F6 RID: 758 RVA: 0x0000F200 File Offset: 0x0000E600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ContBrightIntBitmap(_BITMAPHANDLE*, int, int, int, uint);

	// Token: 0x060002F7 RID: 759 RVA: 0x0000FDF0 File Offset: 0x0000F1F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DynamicBinaryBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x060002F8 RID: 760 RVA: 0x000119F0 File Offset: 0x00010DF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorReplaceWeightsBitmap(_BITMAPHANDLE*, _COLORREPLACE*, uint, uint);

	// Token: 0x060002F9 RID: 761 RVA: 0x00013180 File Offset: 0x00012580
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorReplaceBitmap(_BITMAPHANDLE*, _COLORREPLACE*, uint, int, int, int, uint);

	// Token: 0x060002FA RID: 762 RVA: 0x0001E3A0 File Offset: 0x0001D7A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorThresholdBitmap(_BITMAPHANDLE*, uint, _COMPDATA*, uint);

	// Token: 0x060002FB RID: 763 RVA: 0x0001EA10 File Offset: 0x0001DE10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DesaturateBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x060002FC RID: 764 RVA: 0x0001F1A0 File Offset: 0x0001E5A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GammaCorrectBitmapExt(_BITMAPHANDLE*, uint, uint);

	// Token: 0x060002FD RID: 765 RVA: 0x00020910 File Offset: 0x0001FD10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeHueSatIntBitmap(_BITMAPHANDLE*, int, int, int, _HSIDATA*, uint, uint);

	// Token: 0x060002FE RID: 766 RVA: 0x000215B0 File Offset: 0x000209B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapHue(_BITMAPHANDLE*, int, uint);

	// Token: 0x060002FF RID: 767 RVA: 0x00021E90 File Offset: 0x00021290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapSaturation(_BITMAPHANDLE*, int, uint);

	// Token: 0x06000300 RID: 768 RVA: 0x00022880 File Offset: 0x00021C80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RemapBitmapHue(_BITMAPHANDLE*, uint*, uint*, uint*, uint*, uint, uint);

	// Token: 0x06000301 RID: 769 RVA: 0x00022E70 File Offset: 0x00022270
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntensityDetectBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint);

	// Token: 0x06000302 RID: 770 RVA: 0x00022EB0 File Offset: 0x000222B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorLevelBitmap(_BITMAPHANDLE*, _LVLCLR*, uint);

	// Token: 0x06000303 RID: 771 RVA: 0x00022EC0 File Offset: 0x000222C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AutoColorLevelBitmap(_BITMAPHANDLE*, _LVLCLR*, uint, uint, uint);

	// Token: 0x06000304 RID: 772 RVA: 0x00022EE0 File Offset: 0x000222E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LightControlBitmap(_BITMAPHANDLE*, uint*, uint*, uint*, uint);

	// Token: 0x06000305 RID: 773 RVA: 0x00025E50 File Offset: 0x00025250
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LocalHistoEqualizeBitmap(_BITMAPHANDLE*, int, int, int, int, uint, uint, uint);

	// Token: 0x06000306 RID: 774 RVA: 0x00026730 File Offset: 0x00025B30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChannelMix(_BITMAPHANDLE*, _COLORDATA*, _COLORDATA*, _COLORDATA*, uint);

	// Token: 0x06000307 RID: 775 RVA: 0x000273C0 File Offset: 0x000267C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LineProfile(_BITMAPHANDLE*, tagPOINT, tagPOINT, int**, int**, int**, uint);

	// Token: 0x06000308 RID: 776 RVA: 0x00028520 File Offset: 0x00027920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SwapColors(_BITMAPHANDLE*, uint);

	// Token: 0x06000309 RID: 777 RVA: 0x00028E90 File Offset: 0x00028290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BalanceColors(_BITMAPHANDLE*, _BALANCING*, _BALANCING*, _BALANCING*, uint);

	// Token: 0x0600030A RID: 778 RVA: 0x000298A0 File Offset: 0x00028CA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ConvertToColoredGray(_BITMAPHANDLE*, int, int, int, int, int, int, uint);

	// Token: 0x0600030B RID: 779 RVA: 0x0002A6F0 File Offset: 0x00029AF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_HistoEqualizeBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x0600030C RID: 780 RVA: 0x0002D930 File Offset: 0x0002CD30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GrayScaleBitmapExt(_BITMAPHANDLE*, int, int, int, uint);

	// Token: 0x0600030D RID: 781 RVA: 0x0002E3D0 File Offset: 0x0002D7D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GrayScaleToDuotone(_BITMAPHANDLE*, tagRGBQUAD*, uint, uint);

	// Token: 0x0600030E RID: 782 RVA: 0x0002E8C0 File Offset: 0x0002DCC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GrayScaleToMultitone(_BITMAPHANDLE*, uint, uint, uint*, tagRGBQUAD**, uint);

	// Token: 0x0600030F RID: 783 RVA: 0x0002EA00 File Offset: 0x0002DE00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RemapBitmapIntensity(_BITMAPHANDLE*, int*, uint, uint);

	// Token: 0x06000310 RID: 784 RVA: 0x0002EA60 File Offset: 0x0002DE60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapIntensity(_BITMAPHANDLE*, int, uint);

	// Token: 0x06000311 RID: 785 RVA: 0x0002EB10 File Offset: 0x0002DF10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ChangeBitmapContrast(_BITMAPHANDLE*, int, uint);

	// Token: 0x06000312 RID: 786 RVA: 0x0002EDA0 File Offset: 0x0002E1A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PosterizeBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x06000313 RID: 787 RVA: 0x0002EF90 File Offset: 0x0002E390
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SolarizeBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x06000314 RID: 788 RVA: 0x0002F1F0 File Offset: 0x0002E5F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_InvertBitmap(_BITMAPHANDLE*, uint);

	// Token: 0x06000315 RID: 789 RVA: 0x0002F200 File Offset: 0x0002E600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GammaCorrectBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x06000316 RID: 790 RVA: 0x0002F210 File Offset: 0x0002E610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapHistogram(_BITMAPHANDLE*, ulong*, ulong, uint);

	// Token: 0x06000317 RID: 791 RVA: 0x0002F570 File Offset: 0x0002E970
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StretchBitmapIntensity(_BITMAPHANDLE*, uint);

	// Token: 0x06000318 RID: 792 RVA: 0x0002F880 File Offset: 0x0002EC80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_HistoContrastBitmap(_BITMAPHANDLE*, int, uint);

	// Token: 0x06000319 RID: 793 RVA: 0x0002FD60 File Offset: 0x0002F160
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetBitmapColorCount(_BITMAPHANDLE*, uint*, uint);

	// Token: 0x0600031A RID: 794 RVA: 0x0002FD90 File Offset: 0x0002F190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MultiplyBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x0600031B RID: 795 RVA: 0x00030970 File Offset: 0x0002FD70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ApplyMathLogicBitmap(_BITMAPHANDLE*, int, uint);

	// Token: 0x0600031C RID: 796 RVA: 0x00040C16 File Offset: 0x00040016
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int MulDiv(int, int, int);

	// Token: 0x0600031D RID: 797 RVA: 0x00031430 File Offset: 0x00030830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MathFunctionBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x0600031E RID: 798 RVA: 0x00031510 File Offset: 0x00030910
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorSeparateBitmap(_BITMAPHANDLE*, _BITMAPHANDLE**, uint, uint);

	// Token: 0x0600031F RID: 799 RVA: 0x00033340 File Offset: 0x00032740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColorMergeBitmap(_BITMAPHANDLE*, _BITMAPHANDLE**, uint, uint);

	// Token: 0x06000320 RID: 800 RVA: 0x00033E00 File Offset: 0x00033200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_TemperatureBitmap(_BITMAPHANDLE*, int, uint);

	// Token: 0x06000321 RID: 801 RVA: 0x00034460 File Offset: 0x00033860
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RemoveRedeyeBitmap(_BITMAPHANDLE*, uint, uint, int, uint);

	// Token: 0x06000322 RID: 802 RVA: 0x00036720 File Offset: 0x00035B20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SampleTargetBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x06000323 RID: 803 RVA: 0x0003D460 File Offset: 0x0003C860
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SegmentBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x06000324 RID: 804 RVA: 0x0003F4C0 File Offset: 0x0003E8C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SelectiveColorBitmap(_BITMAPHANDLE*, _SELCLR*, uint);

	// Token: 0x04000001 RID: 1 RVA: 0x00045270 File Offset: 0x00043670
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x00045278 File Offset: 0x00043678
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x00045238 File Offset: 0x00043638
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x00045230 File Offset: 0x00043630
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00045218 File Offset: 0x00043618
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x00045250 File Offset: 0x00043650
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x00045258 File Offset: 0x00043658
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x00045240 File Offset: 0x00043640
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x00045280 File Offset: 0x00043680
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x00045228 File Offset: 0x00043628
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x00045220 File Offset: 0x00043620
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x0008BF2B File Offset: 0x0008972B
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x0008BF28 File Offset: 0x00089728
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x0008BF29 File Offset: 0x00089729
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x0008BF24 File Offset: 0x00089724
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x0004529C File Offset: 0x0004369C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x000452A0 File Offset: 0x000436A0
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x00089024 File Offset: 0x00086824
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00045298 File Offset: 0x00043698
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x000452A4 File Offset: 0x000436A4
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x000452A8 File Offset: 0x000436A8
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x00089020 File Offset: 0x00086820
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x0008BF2A File Offset: 0x0008972A
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x00045260 File Offset: 0x00043660
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x00045248 File Offset: 0x00043648
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x00089030 File Offset: 0x00086830
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x00089040 File Offset: 0x00086840
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x00089050 File Offset: 0x00086850
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x00089060 File Offset: 0x00086860
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x00089070 File Offset: 0x00086870
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x00089080 File Offset: 0x00086880
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x00089090 File Offset: 0x00086890
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x000890A0 File Offset: 0x000868A0
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000890B0 File Offset: 0x000868B0
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000890C0 File Offset: 0x000868C0
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000890D0 File Offset: 0x000868D0
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x00089170 File Offset: 0x00086970
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x00089180 File Offset: 0x00086980
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x00089190 File Offset: 0x00086990
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x000891A0 File Offset: 0x000869A0
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000891B0 File Offset: 0x000869B0
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000891C0 File Offset: 0x000869C0
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000891D0 File Offset: 0x000869D0
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000890E0 File Offset: 0x000868E0
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x000890F0 File Offset: 0x000868F0
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x00089100 File Offset: 0x00086900
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x00089110 File Offset: 0x00086910
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x00089120 File Offset: 0x00086920
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000891E0 File Offset: 0x000869E0
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x00089210 File Offset: 0x00086A10
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x000891F0 File Offset: 0x000869F0
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x00089200 File Offset: 0x00086A00
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x00089130 File Offset: 0x00086930
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x00089140 File Offset: 0x00086940
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x00089150 File Offset: 0x00086950
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x00089160 File Offset: 0x00086960
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x000452B0 File Offset: 0x000436B0
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x000452B8 File Offset: 0x000436B8
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000043 RID: 67
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000044 RID: 68 RVA: 0x0008C110 File Offset: 0x00089910
	internal static ulong __exit_list_size;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000046 RID: 70 RVA: 0x0008C100 File Offset: 0x00089900
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x04000047 RID: 71 RVA: 0x0008C108 File Offset: 0x00089908
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004A RID: 74 RVA: 0x00089258 File Offset: 0x00086A58
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004B RID: 75 RVA: 0x00089358 File Offset: 0x00086B58
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004C RID: 76 RVA: 0x00089268 File Offset: 0x00086A68
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004D RID: 77 RVA: 0x00089278 File Offset: 0x00086A78
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x00089288 File Offset: 0x00086A88
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x0400004F RID: 79 RVA: 0x00089298 File Offset: 0x00086A98
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000050 RID: 80 RVA: 0x00089368 File Offset: 0x00086B68
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000892A8 File Offset: 0x00086AA8
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000892B8 File Offset: 0x00086AB8
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000892C8 File Offset: 0x00086AC8
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000892D8 File Offset: 0x00086AD8
	public static method __m2mep@?__global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x000892E8 File Offset: 0x00086AE8
	public static method __m2mep@?__global_unlock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x00089378 File Offset: 0x00086B78
	public static method __m2mep@?__alloc_global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x000892F8 File Offset: 0x00086AF8
	public static method __m2mep@?__dealloc_global_lock@?A0x27fb6efc@@$$FYAXXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x00089308 File Offset: 0x00086B08
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x00089318 File Offset: 0x00086B18
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x00089388 File Offset: 0x00086B88
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x00089398 File Offset: 0x00086B98
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x00089328 File Offset: 0x00086B28
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x0400005D RID: 93 RVA: 0x000893A8 File Offset: 0x00086BA8
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x00089338 File Offset: 0x00086B38
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005F RID: 95 RVA: 0x000893B8 File Offset: 0x00086BB8
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x00089348 File Offset: 0x00086B48
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000061 RID: 97 RVA: 0x000893C8 File Offset: 0x00086BC8
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000062 RID: 98 RVA: 0x000893D8 File Offset: 0x00086BD8
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x000893E8 File Offset: 0x00086BE8
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000064 RID: 100 RVA: 0x00089408 File Offset: 0x00086C08
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x000893F8 File Offset: 0x00086BF8
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x00089418 File Offset: 0x00086C18
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000067 RID: 103 RVA: 0x00089428 File Offset: 0x00086C28
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x00089438 File Offset: 0x00086C38
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x00045330 File Offset: 0x00043730
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006A RID: 106 RVA: 0x0008E328 File Offset: 0x0008BB28
	internal static double LT_NaN;

	// Token: 0x0400006B RID: 107 RVA: 0x00045600 File Offset: 0x00043A00
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400006C RID: 108 RVA: 0x00045268 File Offset: 0x00043668
	internal static method LT_NaN$initializer$;

	// Token: 0x0400006D RID: 109 RVA: 0x00089450 File Offset: 0x00086C50
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400006E RID: 110 RVA: 0x0008C754 File Offset: 0x00089F54
	internal static int __@@_PchSym_@00@UovzwBFUwlgmvgUrnztvkilxvhhrmtOxloliUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006F RID: 111 RVA: 0x0008BBA0 File Offset: 0x000893A0
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000070 RID: 112 RVA: 0x0008BB90 File Offset: 0x00089390
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000071 RID: 113 RVA: 0x0008BB80 File Offset: 0x00089380
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000072 RID: 114 RVA: 0x0008BB70 File Offset: 0x00089370
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000073 RID: 115 RVA: 0x0008BB60 File Offset: 0x00089360
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000074 RID: 116 RVA: 0x0008BB50 File Offset: 0x00089350
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x0008BB40 File Offset: 0x00089340
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x0008BB30 File Offset: 0x00089330
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x0008BB20 File Offset: 0x00089320
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x0008BB10 File Offset: 0x00089310
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x0008BB00 File Offset: 0x00089300
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x0008BAF0 File Offset: 0x000892F0
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x0008BAE0 File Offset: 0x000892E0
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x0008BAD0 File Offset: 0x000892D0
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x0008BAC0 File Offset: 0x000892C0
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x0008BAB0 File Offset: 0x000892B0
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x0008BAA0 File Offset: 0x000892A0
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x0008BA90 File Offset: 0x00089290
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x0008BA80 File Offset: 0x00089280
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x0008BA70 File Offset: 0x00089270
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x0008BA60 File Offset: 0x00089260
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x0008BA50 File Offset: 0x00089250
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x0008BA40 File Offset: 0x00089240
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x0008BA30 File Offset: 0x00089230
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x0008BA20 File Offset: 0x00089220
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x0008BA10 File Offset: 0x00089210
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x0008BA00 File Offset: 0x00089200
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x0008B9F0 File Offset: 0x000891F0
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x0008B9E0 File Offset: 0x000891E0
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x0008B9D0 File Offset: 0x000891D0
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x0008B9C0 File Offset: 0x000891C0
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x0008B9B0 File Offset: 0x000891B0
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x0008B9A0 File Offset: 0x000891A0
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x0008B990 File Offset: 0x00089190
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x0008B980 File Offset: 0x00089180
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x0008B970 File Offset: 0x00089170
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x0008B960 File Offset: 0x00089160
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x0008B950 File Offset: 0x00089150
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x0008B940 File Offset: 0x00089140
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x0008B930 File Offset: 0x00089130
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x0008B920 File Offset: 0x00089120
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x0008B910 File Offset: 0x00089110
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x0008B900 File Offset: 0x00089100
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x0008B8F0 File Offset: 0x000890F0
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x0008B8E0 File Offset: 0x000890E0
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x0008B8D0 File Offset: 0x000890D0
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x0008B8C0 File Offset: 0x000890C0
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x0008B8B0 File Offset: 0x000890B0
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x0008B8A0 File Offset: 0x000890A0
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x0008B890 File Offset: 0x00089090
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x0008B880 File Offset: 0x00089080
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x0008B870 File Offset: 0x00089070
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x0008B860 File Offset: 0x00089060
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x0008B850 File Offset: 0x00089050
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x0008B840 File Offset: 0x00089040
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x0008B830 File Offset: 0x00089030
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x0008B820 File Offset: 0x00089020
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x0008B810 File Offset: 0x00089010
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x0008B800 File Offset: 0x00089000
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x0008B7F0 File Offset: 0x00088FF0
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x0008B7E0 File Offset: 0x00088FE0
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x0008B7D0 File Offset: 0x00088FD0
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x0008B7C0 File Offset: 0x00088FC0
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x0008B7B0 File Offset: 0x00088FB0
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x0008B7A0 File Offset: 0x00088FA0
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x0008B790 File Offset: 0x00088F90
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x0008B780 File Offset: 0x00088F80
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x0008B770 File Offset: 0x00088F70
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x0008B760 File Offset: 0x00088F60
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x0008B750 File Offset: 0x00088F50
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x0008B740 File Offset: 0x00088F40
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x0008B730 File Offset: 0x00088F30
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x0008B720 File Offset: 0x00088F20
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x0008B710 File Offset: 0x00088F10
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x0008B700 File Offset: 0x00088F00
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x0008B6F0 File Offset: 0x00088EF0
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x0008B6E0 File Offset: 0x00088EE0
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x0008B6D0 File Offset: 0x00088ED0
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x0008B6C0 File Offset: 0x00088EC0
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x0008B6B0 File Offset: 0x00088EB0
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x0008B6A0 File Offset: 0x00088EA0
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x0008B690 File Offset: 0x00088E90
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x0008B680 File Offset: 0x00088E80
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x0008B670 File Offset: 0x00088E70
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x0008B660 File Offset: 0x00088E60
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x0008B650 File Offset: 0x00088E50
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x0008B640 File Offset: 0x00088E40
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x0008B630 File Offset: 0x00088E30
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x0008B620 File Offset: 0x00088E20
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x0008B610 File Offset: 0x00088E10
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x0008B600 File Offset: 0x00088E00
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x0008B5F0 File Offset: 0x00088DF0
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x0008B5E0 File Offset: 0x00088DE0
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x0008B5D0 File Offset: 0x00088DD0
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x0008B5C0 File Offset: 0x00088DC0
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x0008B5B0 File Offset: 0x00088DB0
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x0008B5A0 File Offset: 0x00088DA0
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x0008B590 File Offset: 0x00088D90
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x0008B580 File Offset: 0x00088D80
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x0008B570 File Offset: 0x00088D70
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x0008B560 File Offset: 0x00088D60
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x0008B550 File Offset: 0x00088D50
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x0008B540 File Offset: 0x00088D40
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x0008B530 File Offset: 0x00088D30
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x0008B520 File Offset: 0x00088D20
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x0008B510 File Offset: 0x00088D10
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x0008B500 File Offset: 0x00088D00
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x0008B4F0 File Offset: 0x00088CF0
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x0008B4E0 File Offset: 0x00088CE0
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x0008B4D0 File Offset: 0x00088CD0
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x0008B4C0 File Offset: 0x00088CC0
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x0008B4B0 File Offset: 0x00088CB0
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x0008B4A0 File Offset: 0x00088CA0
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x0008B490 File Offset: 0x00088C90
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x0008B480 File Offset: 0x00088C80
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x0008B470 File Offset: 0x00088C70
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x0008B460 File Offset: 0x00088C60
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x0008B450 File Offset: 0x00088C50
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x0008B440 File Offset: 0x00088C40
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x0008B430 File Offset: 0x00088C30
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x0008B420 File Offset: 0x00088C20
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x0008B410 File Offset: 0x00088C10
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x0008B400 File Offset: 0x00088C00
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x0008B3F0 File Offset: 0x00088BF0
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EB RID: 235 RVA: 0x0008B3E0 File Offset: 0x00088BE0
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x0008B3D0 File Offset: 0x00088BD0
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x0008B3C0 File Offset: 0x00088BC0
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x0008B3B0 File Offset: 0x00088BB0
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x0008B3A0 File Offset: 0x00088BA0
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x0008B390 File Offset: 0x00088B90
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x0008B380 File Offset: 0x00088B80
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x0008B370 File Offset: 0x00088B70
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x0008B360 File Offset: 0x00088B60
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F4 RID: 244 RVA: 0x0008B350 File Offset: 0x00088B50
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x0008B340 File Offset: 0x00088B40
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x0008B330 File Offset: 0x00088B30
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x0008B320 File Offset: 0x00088B20
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000F8 RID: 248 RVA: 0x0008B310 File Offset: 0x00088B10
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000F9 RID: 249 RVA: 0x0008B300 File Offset: 0x00088B00
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x0008B2F0 File Offset: 0x00088AF0
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x0008B2E0 File Offset: 0x00088AE0
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x0008B2D0 File Offset: 0x00088AD0
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x0008B2C0 File Offset: 0x00088AC0
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x0008B2B0 File Offset: 0x00088AB0
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x0008B2A0 File Offset: 0x00088AA0
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x0008B290 File Offset: 0x00088A90
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x0008B280 File Offset: 0x00088A80
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x0008B270 File Offset: 0x00088A70
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000103 RID: 259 RVA: 0x0008B260 File Offset: 0x00088A60
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x0008B250 File Offset: 0x00088A50
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x0008B240 File Offset: 0x00088A40
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x0008B230 File Offset: 0x00088A30
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x0008B220 File Offset: 0x00088A20
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x0008B210 File Offset: 0x00088A10
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x0008B200 File Offset: 0x00088A00
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x0008B1F0 File Offset: 0x000889F0
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x0008B1E0 File Offset: 0x000889E0
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x0008B1D0 File Offset: 0x000889D0
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x0008B1C0 File Offset: 0x000889C0
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x0008B1B0 File Offset: 0x000889B0
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x0008B1A0 File Offset: 0x000889A0
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x0008B190 File Offset: 0x00088990
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x0008B180 File Offset: 0x00088980
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x0008B170 File Offset: 0x00088970
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x0008B160 File Offset: 0x00088960
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x0008B150 File Offset: 0x00088950
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x0008B140 File Offset: 0x00088940
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x0008B130 File Offset: 0x00088930
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x0008B120 File Offset: 0x00088920
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x0008B110 File Offset: 0x00088910
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x0008B100 File Offset: 0x00088900
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x0008B0F0 File Offset: 0x000888F0
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x0008B0E0 File Offset: 0x000888E0
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x0008B0D0 File Offset: 0x000888D0
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x0008B0C0 File Offset: 0x000888C0
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x0008B0B0 File Offset: 0x000888B0
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x0008B0A0 File Offset: 0x000888A0
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x0008B090 File Offset: 0x00088890
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x0008B080 File Offset: 0x00088880
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x0008B070 File Offset: 0x00088870
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x0008B060 File Offset: 0x00088860
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x0008B050 File Offset: 0x00088850
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x0008B040 File Offset: 0x00088840
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x0008B030 File Offset: 0x00088830
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x0008B020 File Offset: 0x00088820
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x0008B010 File Offset: 0x00088810
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x0008B000 File Offset: 0x00088800
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x0008AFF0 File Offset: 0x000887F0
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x0008AFE0 File Offset: 0x000887E0
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x0008AFD0 File Offset: 0x000887D0
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x0008AFC0 File Offset: 0x000887C0
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x0008AFB0 File Offset: 0x000887B0
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x0008AFA0 File Offset: 0x000887A0
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x0008AF90 File Offset: 0x00088790
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x0008AF80 File Offset: 0x00088780
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000132 RID: 306 RVA: 0x0008AF70 File Offset: 0x00088770
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x0008AF60 File Offset: 0x00088760
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x0008AF50 File Offset: 0x00088750
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000135 RID: 309 RVA: 0x0008AF40 File Offset: 0x00088740
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x0008AF30 File Offset: 0x00088730
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x04000137 RID: 311 RVA: 0x0008AF20 File Offset: 0x00088720
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x0008AF10 File Offset: 0x00088710
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x0008AF00 File Offset: 0x00088700
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013A RID: 314 RVA: 0x0008AEF0 File Offset: 0x000886F0
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x0008AEE0 File Offset: 0x000886E0
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x0008AED0 File Offset: 0x000886D0
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x0008AEC0 File Offset: 0x000886C0
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x0008AEB0 File Offset: 0x000886B0
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x0400013F RID: 319 RVA: 0x0008AEA0 File Offset: 0x000886A0
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x0008AE90 File Offset: 0x00088690
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x0008AE80 File Offset: 0x00088680
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x0008AE70 File Offset: 0x00088670
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x0008AE60 File Offset: 0x00088660
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x0008AE50 File Offset: 0x00088650
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x0008AE40 File Offset: 0x00088640
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x0008AE30 File Offset: 0x00088630
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x0008AE20 File Offset: 0x00088620
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x0008AE10 File Offset: 0x00088610
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x0008AE00 File Offset: 0x00088600
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x0008ADF0 File Offset: 0x000885F0
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x0008ADE0 File Offset: 0x000885E0
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x0008ADD0 File Offset: 0x000885D0
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x0008ADC0 File Offset: 0x000885C0
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x0008ADB0 File Offset: 0x000885B0
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x0008ADA0 File Offset: 0x000885A0
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x0008AD90 File Offset: 0x00088590
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x0008AD80 File Offset: 0x00088580
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x0008AD70 File Offset: 0x00088570
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x0008AD60 File Offset: 0x00088560
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x0008AD50 File Offset: 0x00088550
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x0008AD40 File Offset: 0x00088540
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x0008AD30 File Offset: 0x00088530
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x0008AD20 File Offset: 0x00088520
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x0008AD10 File Offset: 0x00088510
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x0008AD00 File Offset: 0x00088500
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x0008ACF0 File Offset: 0x000884F0
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x0008ACE0 File Offset: 0x000884E0
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x0008ACD0 File Offset: 0x000884D0
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x0008ACC0 File Offset: 0x000884C0
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x0008ACB0 File Offset: 0x000884B0
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x0008ACA0 File Offset: 0x000884A0
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x0008AC90 File Offset: 0x00088490
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x0008AC80 File Offset: 0x00088480
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x0008AC70 File Offset: 0x00088470
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x0008AC60 File Offset: 0x00088460
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x0008AC50 File Offset: 0x00088450
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x0008AC40 File Offset: 0x00088440
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x0008AC30 File Offset: 0x00088430
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x0008AC20 File Offset: 0x00088420
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x0008AC10 File Offset: 0x00088410
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x0008AC00 File Offset: 0x00088400
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x0008ABF0 File Offset: 0x000883F0
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x0008ABE0 File Offset: 0x000883E0
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x0008ABD0 File Offset: 0x000883D0
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x0008ABC0 File Offset: 0x000883C0
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x0008ABB0 File Offset: 0x000883B0
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x0008ABA0 File Offset: 0x000883A0
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x0008AB90 File Offset: 0x00088390
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x0008AB80 File Offset: 0x00088380
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x0008AB70 File Offset: 0x00088370
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x0008AB60 File Offset: 0x00088360
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x0008AB50 File Offset: 0x00088350
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x0008AB40 File Offset: 0x00088340
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x0008AB30 File Offset: 0x00088330
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x0008AB20 File Offset: 0x00088320
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x0008AB10 File Offset: 0x00088310
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x0008AB00 File Offset: 0x00088300
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x0008AAF0 File Offset: 0x000882F0
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x0008AAE0 File Offset: 0x000882E0
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x0008AAD0 File Offset: 0x000882D0
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x0008AAC0 File Offset: 0x000882C0
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x0008AAB0 File Offset: 0x000882B0
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x0008AAA0 File Offset: 0x000882A0
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x0008AA90 File Offset: 0x00088290
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x0008AA80 File Offset: 0x00088280
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x0008AA70 File Offset: 0x00088270
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x0008AA60 File Offset: 0x00088260
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x0008AA50 File Offset: 0x00088250
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x0008AA40 File Offset: 0x00088240
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x0008AA30 File Offset: 0x00088230
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x0008AA20 File Offset: 0x00088220
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x0008AA10 File Offset: 0x00088210
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x0008AA00 File Offset: 0x00088200
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x0008A9F0 File Offset: 0x000881F0
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x0008A9E0 File Offset: 0x000881E0
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x0008A9D0 File Offset: 0x000881D0
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x0008A9C0 File Offset: 0x000881C0
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x0008A9B0 File Offset: 0x000881B0
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x0008A9A0 File Offset: 0x000881A0
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x0008A990 File Offset: 0x00088190
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x0008A980 File Offset: 0x00088180
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x0008A970 File Offset: 0x00088170
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x0008A960 File Offset: 0x00088160
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x0008A950 File Offset: 0x00088150
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x0008A940 File Offset: 0x00088140
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x0008A930 File Offset: 0x00088130
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x0008A920 File Offset: 0x00088120
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x0008A910 File Offset: 0x00088110
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x0008A900 File Offset: 0x00088100
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x0008A8F0 File Offset: 0x000880F0
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x0008A8E0 File Offset: 0x000880E0
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x0008A8D0 File Offset: 0x000880D0
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x0008A8C0 File Offset: 0x000880C0
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x0008A8B0 File Offset: 0x000880B0
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x0008A8A0 File Offset: 0x000880A0
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x0008A890 File Offset: 0x00088090
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x0008A880 File Offset: 0x00088080
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x0008A870 File Offset: 0x00088070
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x0008A860 File Offset: 0x00088060
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x0008A850 File Offset: 0x00088050
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x0008A840 File Offset: 0x00088040
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x0008A830 File Offset: 0x00088030
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A7 RID: 423 RVA: 0x0008A820 File Offset: 0x00088020
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x0008A810 File Offset: 0x00088010
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x0008A800 File Offset: 0x00088000
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x0008A7F0 File Offset: 0x00087FF0
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x0008A7E0 File Offset: 0x00087FE0
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x0008A7D0 File Offset: 0x00087FD0
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x0008A7C0 File Offset: 0x00087FC0
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x0008A7B0 File Offset: 0x00087FB0
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x0008A7A0 File Offset: 0x00087FA0
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x0008A790 File Offset: 0x00087F90
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x0008A780 File Offset: 0x00087F80
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x0008A770 File Offset: 0x00087F70
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x0008A760 File Offset: 0x00087F60
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x0008A750 File Offset: 0x00087F50
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x0008A740 File Offset: 0x00087F40
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x0008A730 File Offset: 0x00087F30
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x0008A720 File Offset: 0x00087F20
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x0008A710 File Offset: 0x00087F10
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x0008A700 File Offset: 0x00087F00
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x0008A6F0 File Offset: 0x00087EF0
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x0008A6E0 File Offset: 0x00087EE0
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x0008A6D0 File Offset: 0x00087ED0
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x0008A6C0 File Offset: 0x00087EC0
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x0008A6B0 File Offset: 0x00087EB0
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x0008A6A0 File Offset: 0x00087EA0
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x0008A690 File Offset: 0x00087E90
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x0008A680 File Offset: 0x00087E80
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x0008A670 File Offset: 0x00087E70
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x0008A660 File Offset: 0x00087E60
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x0008A650 File Offset: 0x00087E50
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x0008A640 File Offset: 0x00087E40
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C6 RID: 454 RVA: 0x0008A630 File Offset: 0x00087E30
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x0008A620 File Offset: 0x00087E20
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x0008A610 File Offset: 0x00087E10
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001C9 RID: 457 RVA: 0x0008A600 File Offset: 0x00087E00
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x0008A5F0 File Offset: 0x00087DF0
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x0008A5E0 File Offset: 0x00087DE0
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x0008A5D0 File Offset: 0x00087DD0
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x0008A5C0 File Offset: 0x00087DC0
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x0008A5B0 File Offset: 0x00087DB0
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x0008A5A0 File Offset: 0x00087DA0
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x0008A590 File Offset: 0x00087D90
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x0008A580 File Offset: 0x00087D80
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x0008A570 File Offset: 0x00087D70
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x0008A560 File Offset: 0x00087D60
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x0008A550 File Offset: 0x00087D50
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x0008A540 File Offset: 0x00087D40
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x0008A530 File Offset: 0x00087D30
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x0008A520 File Offset: 0x00087D20
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x0008A510 File Offset: 0x00087D10
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x0008A500 File Offset: 0x00087D00
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x0008A4F0 File Offset: 0x00087CF0
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x0008A4E0 File Offset: 0x00087CE0
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x0008A4D0 File Offset: 0x00087CD0
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x0008A4C0 File Offset: 0x00087CC0
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x0008A4B0 File Offset: 0x00087CB0
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x0008A4A0 File Offset: 0x00087CA0
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x0008A490 File Offset: 0x00087C90
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x0008A480 File Offset: 0x00087C80
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x0008A470 File Offset: 0x00087C70
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x0008A460 File Offset: 0x00087C60
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x0008A450 File Offset: 0x00087C50
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x0008A440 File Offset: 0x00087C40
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x0008A430 File Offset: 0x00087C30
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x0008A420 File Offset: 0x00087C20
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x0008A410 File Offset: 0x00087C10
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x0008A400 File Offset: 0x00087C00
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x0008A3F0 File Offset: 0x00087BF0
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x0008A3E0 File Offset: 0x00087BE0
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x0008A3D0 File Offset: 0x00087BD0
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x0008A3C0 File Offset: 0x00087BC0
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x0008A3B0 File Offset: 0x00087BB0
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x0008A3A0 File Offset: 0x00087BA0
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x0008A390 File Offset: 0x00087B90
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x0008A380 File Offset: 0x00087B80
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x0008A370 File Offset: 0x00087B70
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x0008A360 File Offset: 0x00087B60
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x0008A350 File Offset: 0x00087B50
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x0008A340 File Offset: 0x00087B40
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x0008A330 File Offset: 0x00087B30
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x0008A320 File Offset: 0x00087B20
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x0008A310 File Offset: 0x00087B10
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x0008A300 File Offset: 0x00087B00
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x0008A2F0 File Offset: 0x00087AF0
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x0008A2E0 File Offset: 0x00087AE0
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x0008A2D0 File Offset: 0x00087AD0
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x0008A2C0 File Offset: 0x00087AC0
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x0008A2B0 File Offset: 0x00087AB0
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x0008A2A0 File Offset: 0x00087AA0
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x0008A290 File Offset: 0x00087A90
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x0008A280 File Offset: 0x00087A80
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x0008A270 File Offset: 0x00087A70
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x0008A260 File Offset: 0x00087A60
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x0008A250 File Offset: 0x00087A50
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x0008A240 File Offset: 0x00087A40
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x0008A230 File Offset: 0x00087A30
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x0008A220 File Offset: 0x00087A20
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x0008A210 File Offset: 0x00087A10
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x0008A200 File Offset: 0x00087A00
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x0008A1F0 File Offset: 0x000879F0
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x0008A1E0 File Offset: 0x000879E0
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020C RID: 524 RVA: 0x0008A1D0 File Offset: 0x000879D0
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x0008A1C0 File Offset: 0x000879C0
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x0008A1B0 File Offset: 0x000879B0
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020F RID: 527 RVA: 0x0008A1A0 File Offset: 0x000879A0
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x0008A190 File Offset: 0x00087990
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x0008A180 File Offset: 0x00087980
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x0008A170 File Offset: 0x00087970
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x0008A160 File Offset: 0x00087960
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x0008A150 File Offset: 0x00087950
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000215 RID: 533 RVA: 0x0008A140 File Offset: 0x00087940
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x0008A130 File Offset: 0x00087930
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x0008A120 File Offset: 0x00087920
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000218 RID: 536 RVA: 0x0008A110 File Offset: 0x00087910
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x0008A100 File Offset: 0x00087900
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x0008A0F0 File Offset: 0x000878F0
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x0008A0E0 File Offset: 0x000878E0
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x0008A0D0 File Offset: 0x000878D0
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x0008A0C0 File Offset: 0x000878C0
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x0008A0B0 File Offset: 0x000878B0
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x0008A0A0 File Offset: 0x000878A0
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x0008A090 File Offset: 0x00087890
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x0008A080 File Offset: 0x00087880
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x0008A070 File Offset: 0x00087870
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x0008A060 File Offset: 0x00087860
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x0008A050 File Offset: 0x00087850
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x0008A040 File Offset: 0x00087840
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x0008A030 File Offset: 0x00087830
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x0008A020 File Offset: 0x00087820
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x0008A010 File Offset: 0x00087810
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x0008A000 File Offset: 0x00087800
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x00089FF0 File Offset: 0x000877F0
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x00089FE0 File Offset: 0x000877E0
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x00089FD0 File Offset: 0x000877D0
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x00089FC0 File Offset: 0x000877C0
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x00089FB0 File Offset: 0x000877B0
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x00089FA0 File Offset: 0x000877A0
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x00089F90 File Offset: 0x00087790
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x00089F80 File Offset: 0x00087780
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x00089F70 File Offset: 0x00087770
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x00089F60 File Offset: 0x00087760
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x00089F50 File Offset: 0x00087750
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x00089F40 File Offset: 0x00087740
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x00089F30 File Offset: 0x00087730
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x00089F20 File Offset: 0x00087720
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x00089F10 File Offset: 0x00087710
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x00089F00 File Offset: 0x00087700
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x00089EF0 File Offset: 0x000876F0
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x00089EE0 File Offset: 0x000876E0
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x00089ED0 File Offset: 0x000876D0
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x00089EC0 File Offset: 0x000876C0
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x00089EB0 File Offset: 0x000876B0
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x00089EA0 File Offset: 0x000876A0
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x00089E90 File Offset: 0x00087690
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x00089E80 File Offset: 0x00087680
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x00089E70 File Offset: 0x00087670
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x00089E60 File Offset: 0x00087660
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x00089E50 File Offset: 0x00087650
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x00089E40 File Offset: 0x00087640
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x00089E30 File Offset: 0x00087630
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x00089E20 File Offset: 0x00087620
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x00089E10 File Offset: 0x00087610
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x00089E00 File Offset: 0x00087600
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x00089DF0 File Offset: 0x000875F0
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x00089DE0 File Offset: 0x000875E0
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x00089DD0 File Offset: 0x000875D0
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x00089DC0 File Offset: 0x000875C0
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x00089DB0 File Offset: 0x000875B0
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x00089DA0 File Offset: 0x000875A0
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x00089D90 File Offset: 0x00087590
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x00089D80 File Offset: 0x00087580
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x00089D70 File Offset: 0x00087570
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x00089D60 File Offset: 0x00087560
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x00089D50 File Offset: 0x00087550
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x00089D40 File Offset: 0x00087540
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x00089D30 File Offset: 0x00087530
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x00089D20 File Offset: 0x00087520
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x00089D10 File Offset: 0x00087510
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x00089D00 File Offset: 0x00087500
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x00089CF0 File Offset: 0x000874F0
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x00089CE0 File Offset: 0x000874E0
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x00089CD0 File Offset: 0x000874D0
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x00089CC0 File Offset: 0x000874C0
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x00089CB0 File Offset: 0x000874B0
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x00089CA0 File Offset: 0x000874A0
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x00089C90 File Offset: 0x00087490
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x00089C80 File Offset: 0x00087480
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x00089C70 File Offset: 0x00087470
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x00089C60 File Offset: 0x00087460
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x00089C50 File Offset: 0x00087450
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x00089C40 File Offset: 0x00087440
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x00089C30 File Offset: 0x00087430
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x00089C20 File Offset: 0x00087420
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x00089C10 File Offset: 0x00087410
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x00089C00 File Offset: 0x00087400
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x00089BF0 File Offset: 0x000873F0
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x00089BE0 File Offset: 0x000873E0
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x00089BD0 File Offset: 0x000873D0
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x00089BC0 File Offset: 0x000873C0
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x00089BB0 File Offset: 0x000873B0
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x00089BA0 File Offset: 0x000873A0
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x00089B90 File Offset: 0x00087390
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x00089B80 File Offset: 0x00087380
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x00089B70 File Offset: 0x00087370
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x00089B60 File Offset: 0x00087360
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x00089B50 File Offset: 0x00087350
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x00089B40 File Offset: 0x00087340
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x00089B30 File Offset: 0x00087330
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x00089B20 File Offset: 0x00087320
	public static method __m2mep@?L_ImageProcessInit@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_IMAGEPROCESSDATA@@I@Z;

	// Token: 0x04000278 RID: 632 RVA: 0x00089B10 File Offset: 0x00087310
	public static method __m2mep@?L_ImageProcessSetOutputBits@@$$FYAXPEAU_IMAGEPROCESSDATA@@HH@Z;

	// Token: 0x04000279 RID: 633 RVA: 0x00089B00 File Offset: 0x00087300
	public static method __m2mep@?L_ImageProcessInitStatus@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400027A RID: 634 RVA: 0x00089AF0 File Offset: 0x000872F0
	public static method __m2mep@?L_IntContourFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@FFFHI@Z;

	// Token: 0x0400027B RID: 635 RVA: 0x00089AE0 File Offset: 0x000872E0
	public static method __m2mep@?L_ImageProcessInitStatusExt@@$$FYAHPEAU_IMAGEPROCESSDATA@@HH@Z;

	// Token: 0x0400027C RID: 636 RVA: 0x00089AD0 File Offset: 0x000872D0
	public static method __m2mep@?L_ImageProcessInitStatusRgn@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400027D RID: 637 RVA: 0x00089AC0 File Offset: 0x000872C0
	public static method __m2mep@?L_ImageProcessInitStatusRgnExt@@$$FYAHPEAU_IMAGEPROCESSDATA@@HH@Z;

	// Token: 0x0400027E RID: 638 RVA: 0x00089AB0 File Offset: 0x000872B0
	public static method __m2mep@?L_ImageProcessInitStatusRct@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAUtagRECT@@@Z;

	// Token: 0x0400027F RID: 639 RVA: 0x00089AA0 File Offset: 0x000872A0
	public static method __m2mep@?L_ImageProcessInitStatusRctExt@@$$FYAHPEAU_IMAGEPROCESSDATA@@HHPEAUtagRECT@@@Z;

	// Token: 0x04000280 RID: 640 RVA: 0x00089A90 File Offset: 0x00087290
	public static method __m2mep@?L_ImageProcessGet@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAI2@Z;

	// Token: 0x04000281 RID: 641 RVA: 0x00089A80 File Offset: 0x00087280
	public static method __m2mep@?L_ImageProcessPutReal@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAIIH@Z;

	// Token: 0x04000282 RID: 642 RVA: 0x00089A70 File Offset: 0x00087270
	public static method __m2mep@?L_ImageProcessPut@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAII@Z;

	// Token: 0x04000283 RID: 643 RVA: 0x00089A60 File Offset: 0x00087260
	public static method __m2mep@?L_ImageProcessPutNoInc@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAII@Z;

	// Token: 0x04000284 RID: 644 RVA: 0x00089A50 File Offset: 0x00087250
	public static method __m2mep@?L_ImageProcessGetClipRect@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAUtagRECT@@@Z;

	// Token: 0x04000285 RID: 645 RVA: 0x00089A40 File Offset: 0x00087240
	public static method __m2mep@?L_ImageProcessNumComponents@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000286 RID: 646 RVA: 0x00089A30 File Offset: 0x00087230
	public static method __m2mep@?L_ImageProcessBitsPerComponent@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000287 RID: 647 RVA: 0x00089A20 File Offset: 0x00087220
	public static method __m2mep@?L_ImageProcessGetScanSize@@$$FYAIPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000288 RID: 648 RVA: 0x00089A10 File Offset: 0x00087210
	public static method __m2mep@?L_ImageProcessAllocScan@@$$FYAPEAEPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000289 RID: 649 RVA: 0x00089A00 File Offset: 0x00087200
	public static method __m2mep@?L_ImageProcessTerm@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400028A RID: 650 RVA: 0x000899F0 File Offset: 0x000871F0
	public static method __m2mep@?L_ImageProcessAllocClipScanData@@$$FYAPEAIPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400028B RID: 651 RVA: 0x000899E0 File Offset: 0x000871E0
	public static method __m2mep@?L_ImageProcessUpdateStatus@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400028C RID: 652 RVA: 0x000899D0 File Offset: 0x000871D0
	public static method __m2mep@?L_ImageProcessGet8Gray@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAI2@Z;

	// Token: 0x0400028D RID: 653 RVA: 0x000899C0 File Offset: 0x000871C0
	public static method __m2mep@?L_ImageProcessPut8Gray@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAII@Z;

	// Token: 0x0400028E RID: 654 RVA: 0x000899B0 File Offset: 0x000871B0
	public static method __m2mep@?L_NoProcessingNeeded@@$$FYAHXZ;

	// Token: 0x0400028F RID: 655 RVA: 0x000899A0 File Offset: 0x000871A0
	public static method __m2mep@?L_InitStatus@@$$FYAHPEAU_STATUSDATA@@@Z;

	// Token: 0x04000290 RID: 656 RVA: 0x00089990 File Offset: 0x00087190
	public static method __m2mep@?L_InitStatusStep@@$$FYAHPEAU_STATUSDATA@@H@Z;

	// Token: 0x04000291 RID: 657 RVA: 0x00089980 File Offset: 0x00087180
	public static method __m2mep@?L_UpdateStatus@@$$FYAHPEAU_STATUSDATA@@H@Z;

	// Token: 0x04000292 RID: 658 RVA: 0x00089970 File Offset: 0x00087170
	public static method __m2mep@?GetMin8@@$$FYAHPEAI@Z;

	// Token: 0x04000293 RID: 659 RVA: 0x00089960 File Offset: 0x00087160
	public static method __m2mep@?GetMinFast8@@$$FYAHPEAIHHH@Z;

	// Token: 0x04000294 RID: 660 RVA: 0x00089950 File Offset: 0x00087150
	public static method __m2mep@?GetMin16@@$$FYAXPEAPEAIPEAH1@Z;

	// Token: 0x04000295 RID: 661 RVA: 0x00089940 File Offset: 0x00087140
	public static method __m2mep@?GetMinFast16@@$$FYAXPEAPEAIHPEAH1H@Z;

	// Token: 0x04000296 RID: 662 RVA: 0x00089930 File Offset: 0x00087130
	public static method __m2mep@?GetMax8@@$$FYAHPEAI@Z;

	// Token: 0x04000297 RID: 663 RVA: 0x00089920 File Offset: 0x00087120
	public static method __m2mep@?GetMaxFast8@@$$FYAHPEAIH@Z;

	// Token: 0x04000298 RID: 664 RVA: 0x00089910 File Offset: 0x00087110
	public static method __m2mep@?GetMax16@@$$FYAXPEAPEAIPEAH1@Z;

	// Token: 0x04000299 RID: 665 RVA: 0x00089900 File Offset: 0x00087100
	public static method __m2mep@?GetMaxFast16@@$$FYAXPEAPEAIHPEAH1H@Z;

	// Token: 0x0400029A RID: 666 RVA: 0x000898F0 File Offset: 0x000870F0
	public static method __m2mep@?Dry_AsendScans@@$$FYAXPEAPEAE0HH@Z;

	// Token: 0x0400029B RID: 667 RVA: 0x000898E0 File Offset: 0x000870E0
	public static method __m2mep@?L_IntAverageFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x0400029C RID: 668 RVA: 0x000898D0 File Offset: 0x000870D0
	public static method __m2mep@?L_IntColorSeparateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU1@II@Z;

	// Token: 0x0400029D RID: 669 RVA: 0x000898C0 File Offset: 0x000870C0
	public static method __m2mep@?L_IntGetMinMaxVal@@$$FYAHPEAU_BITMAPHANDLE@@PEAH1@Z;

	// Token: 0x0400029E RID: 670 RVA: 0x000898B0 File Offset: 0x000870B0
	public static method __m2mep@?AsendScans@@$$FYAXPEAPEAE0HH@Z;

	// Token: 0x0400029F RID: 671 RVA: 0x000898A0 File Offset: 0x000870A0
	public static method __m2mep@?L_IntChangeBitmapIntensity@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040002A0 RID: 672 RVA: 0x00089890 File Offset: 0x00087090
	public static method __m2mep@?GetFillColor@@$$FYAXPEAEKHH@Z;

	// Token: 0x040002A1 RID: 673 RVA: 0x00089880 File Offset: 0x00087080
	public static method __m2mep@?L_IntInvertBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002A2 RID: 674 RVA: 0x00089870 File Offset: 0x00087070
	public static method __m2mep@?L_IntGetBitmapHistogram@@$$FYAHPEAU_BITMAPHANDLE@@PEA_KIIHH@Z;

	// Token: 0x040002A3 RID: 675 RVA: 0x00089860 File Offset: 0x00087060
	public static method __m2mep@?LUTBitmapHistogram@@$$FYAHPEAU_BITMAPHANDLE@@PEA_KIPEAII@Z;

	// Token: 0x040002A4 RID: 676 RVA: 0x00089850 File Offset: 0x00087050
	public static method __m2mep@?InitAlisMask@@$$FYAXPEAPEAU_ALISDATA@@@Z;

	// Token: 0x040002A5 RID: 677 RVA: 0x00089840 File Offset: 0x00087040
	public static method __m2mep@?L_IntAddBitmapNoise@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x040002A6 RID: 678 RVA: 0x00089830 File Offset: 0x00087030
	public static method __m2mep@?L_IntGaussianFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040002A7 RID: 679 RVA: 0x00089820 File Offset: 0x00087020
	public static method __m2mep@?GetHistogram8@@$$FYAXPEAPEAEHPEAIHHIIHHH@Z;

	// Token: 0x040002A8 RID: 680 RVA: 0x00089810 File Offset: 0x00087010
	public static method __m2mep@?GetHistoGray16@@$$FYAXPEAPEAEHPEAPEAIHHHHHHH@Z;

	// Token: 0x040002A9 RID: 681 RVA: 0x00089800 File Offset: 0x00087000
	public static method __m2mep@?L_IntCombineBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040002AA RID: 682 RVA: 0x000897F0 File Offset: 0x00086FF0
	public static method __m2mep@?GetRowRad@@$$FYAXPEAN0HH@Z;

	// Token: 0x040002AB RID: 683 RVA: 0x000897E0 File Offset: 0x00086FE0
	public static method __m2mep@?L_FreeHandLightBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LIGHTPARAMS@@@Z;

	// Token: 0x040002AC RID: 684 RVA: 0x000897D0 File Offset: 0x00086FD0
	public static method __m2mep@?L_TrigLightBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LIGHTPARAMS@@@Z;

	// Token: 0x040002AD RID: 685 RVA: 0x000897C0 File Offset: 0x00086FC0
	public static method __m2mep@?L_LinearLightBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LIGHTPARAMS@@@Z;

	// Token: 0x040002AE RID: 686 RVA: 0x000897B0 File Offset: 0x00086FB0
	public static method __m2mep@?CreateMask@@$$FYAHPEAGN@Z;

	// Token: 0x040002AF RID: 687 RVA: 0x000897A0 File Offset: 0x00086FA0
	public static method __m2mep@?RGB_YUV@@$$FYAXPEAEPEAFH@Z;

	// Token: 0x040002B0 RID: 688 RVA: 0x00089790 File Offset: 0x00086F90
	public static method __m2mep@?YUV_RGB@@$$FYAXPEAEPEAFH@Z;

	// Token: 0x040002B1 RID: 689 RVA: 0x00089780 File Offset: 0x00086F80
	public static method __m2mep@?SBK_IncStatus@@$$FYAHPEAXH@Z;

	// Token: 0x040002B2 RID: 690 RVA: 0x00089770 File Offset: 0x00086F70
	public static method __m2mep@?L_IntMaxFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002B3 RID: 691 RVA: 0x00089760 File Offset: 0x00086F60
	public static method __m2mep@?L_IntMinFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002B4 RID: 692 RVA: 0x00089750 File Offset: 0x00086F50
	public static method __m2mep@?GetLine@@$$J0YAHPEAXPEAEHHHH@Z;

	// Token: 0x040002B5 RID: 693 RVA: 0x00089740 File Offset: 0x00086F40
	public static method __m2mep@?L_IntIntensityDetectBitmap@@$$FYAHPEAU_BITMAPHANDLE@@_K1KKI@Z;

	// Token: 0x040002B6 RID: 694 RVA: 0x00089730 File Offset: 0x00086F30
	public static method __m2mep@?L_IntColorLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LVLCLR@@I@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x00089720 File Offset: 0x00086F20
	public static method __m2mep@?L_IntEdgeDetectEffectBitmap@@$$FYAHPEAU_BITMAPHANDLE@@III@Z;

	// Token: 0x040002B8 RID: 696 RVA: 0x00089710 File Offset: 0x00086F10
	public static method __m2mep@?AutoColorLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LVLCLR@@IIIHH@Z;

	// Token: 0x040002B9 RID: 697 RVA: 0x00089700 File Offset: 0x00086F00
	public static method __m2mep@?L_Internal_SkeletonBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002BA RID: 698 RVA: 0x000896F0 File Offset: 0x00086EF0
	public static method __m2mep@?L_IntHolesRemovalBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002BB RID: 699 RVA: 0x000896E0 File Offset: 0x00086EE0
	public static method __m2mep@?L_IntLightControlBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAI11I@Z;

	// Token: 0x040002BC RID: 700 RVA: 0x000896D0 File Offset: 0x00086ED0
	public static method __m2mep@?L_IntGrayScaleBitmapExt@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040002BD RID: 701 RVA: 0x000896C0 File Offset: 0x00086EC0
	public static method __m2mep@?L_IntGetObjectInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAI1PEAH1H@Z;

	// Token: 0x040002BE RID: 702 RVA: 0x000896B0 File Offset: 0x00086EB0
	public static method __m2mep@?ApplyGaussianFilter@@$$FYAHPEAU_BITMAPHANDLE@@HIHH@Z;

	// Token: 0x040002BF RID: 703 RVA: 0x000896A0 File Offset: 0x00086EA0
	public static method __m2mep@?L_IntAutoColorLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LVLCLR@@III@Z;

	// Token: 0x040002C0 RID: 704 RVA: 0x00089690 File Offset: 0x00086E90
	public static method __m2mep@?AllocRemapTable@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAIPEAI@Z;

	// Token: 0x040002C1 RID: 705 RVA: 0x00089680 File Offset: 0x00086E80
	public static method __m2mep@?ConvertToSignedLut@@$$FYAXPEAII@Z;

	// Token: 0x040002C2 RID: 706 RVA: 0x00089670 File Offset: 0x00086E70
	public static method __m2mep@?GetBitmapHistogram@@$$FYAHPEAU_BITMAPHANDLE@@PEA_KIHH@Z;

	// Token: 0x040002C3 RID: 707 RVA: 0x00089660 File Offset: 0x00086E60
	public static method __m2mep@?L_IntRemapBitmapIntensity@@$$FYAHPEAU_BITMAPHANDLE@@PEAHIIHH@Z;

	// Token: 0x040002C4 RID: 708 RVA: 0x00089650 File Offset: 0x00086E50
	public static method __m2mep@?RemapInterval@@$$FYAXHHHHPEAI@Z;

	// Token: 0x040002C5 RID: 709 RVA: 0x00089640 File Offset: 0x00086E40
	public static method __m2mep@?GetAttrib16@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAH@Z;

	// Token: 0x040002C6 RID: 710 RVA: 0x00089630 File Offset: 0x00086E30
	public static method __m2mep@?GaussianFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIH@Z;

	// Token: 0x040002C7 RID: 711 RVA: 0x00089620 File Offset: 0x00086E20
	public static method __m2mep@?L_ConvertBitmapSignedToUnsigned2@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002C8 RID: 712 RVA: 0x00089610 File Offset: 0x00086E10
	public static method __m2mep@?RemapBitmapIntensity@@$$FYAHPEAU_BITMAPHANDLE@@PEAIIHH@Z;

	// Token: 0x040002C9 RID: 713 RVA: 0x00089600 File Offset: 0x00086E00
	public static method __m2mep@?FillRange@@$$FYAXPEAIIIII@Z;

	// Token: 0x040002CA RID: 714 RVA: 0x000895F0 File Offset: 0x00086DF0
	public static method __m2mep@?GetRemapLength@@$$FYAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002CB RID: 715 RVA: 0x000895E0 File Offset: 0x00086DE0
	public static method __m2mep@?L_IntGetUserLookUpTable@@$$FYAIPEAIIPEAUtagPOINT@@I0@Z;

	// Token: 0x040002CC RID: 716 RVA: 0x000895D0 File Offset: 0x00086DD0
	public static method __m2mep@?L_IntGetFunctionalLookupTable@@$$FYAIPEAHIHHHI@Z;

	// Token: 0x040002CD RID: 717 RVA: 0x000895C0 File Offset: 0x00086DC0
	public static method __m2mep@?DuplicatEdgePnt@@$$FYAIPEAUtagPOINT@@I@Z;

	// Token: 0x040002CE RID: 718 RVA: 0x000895B0 File Offset: 0x00086DB0
	public static method __m2mep@?CopyPntArray@@$$FYAIPEAUtagPOINT@@0I@Z;

	// Token: 0x040002CF RID: 719 RVA: 0x000895A0 File Offset: 0x00086DA0
	public static method __m2mep@?SortUserPnt@@$$FYAIPEAUtagPOINT@@HH@Z;

	// Token: 0x040002D0 RID: 720 RVA: 0x00089590 File Offset: 0x00086D90
	public static method __m2mep@?L_IntConvertBitmapUnsignedToSigned@@$$FYAHPEAU_BITMAPHANDLE@@IH@Z;

	// Token: 0x040002D1 RID: 721 RVA: 0x00089580 File Offset: 0x00086D80
	public static method __m2mep@?L_IntConvertBitmapSignedToUnsigned@@$$FYAHPEAU_BITMAPHANDLE@@IH@Z;

	// Token: 0x040002D2 RID: 722 RVA: 0x00089570 File Offset: 0x00086D70
	public static method __m2mep@?L_IntEdgeDetectorBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040002D3 RID: 723 RVA: 0x00089560 File Offset: 0x00086D60
	public static method __m2mep@?L_IntGetLinearVOILUT@@$$FYAHPEAU_BITMAPHANDLE@@PEAN1@Z;

	// Token: 0x040002D4 RID: 724 RVA: 0x00089550 File Offset: 0x00086D50
	public static method __m2mep@?L_IntMotionBlurBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHH@Z;

	// Token: 0x040002D5 RID: 725 RVA: 0x00089540 File Offset: 0x00086D40
	public static method __m2mep@?L_IntMultiplyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002D6 RID: 726 RVA: 0x00089530 File Offset: 0x00086D30
	public static method __m2mep@?L_IntUserFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_USERFLT@@@Z;

	// Token: 0x040002D7 RID: 727 RVA: 0x00089520 File Offset: 0x00086D20
	public static method __m2mep@?L_IntGammaCorrectBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x040002D8 RID: 728 RVA: 0x00089510 File Offset: 0x00086D10
	public static method __m2mep@?L_IntUnsharpMaskBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHI@Z;

	// Token: 0x040002D9 RID: 729 RVA: 0x00089500 File Offset: 0x00086D00
	public static method __m2mep@?L_IntAdaptiveContrastBitmap@@$$FYAHPEAU_BITMAPHANDLE@@III@Z;

	// Token: 0x040002DA RID: 730 RVA: 0x000894F0 File Offset: 0x00086CF0
	public static method __m2mep@?L_IntGetRgnContourPoints@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUtagPOINT@@PEAII@Z;

	// Token: 0x040002DB RID: 731 RVA: 0x000894E0 File Offset: 0x00086CE0
	public static method __m2mep@?L_IntResizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@IIH@Z;

	// Token: 0x040002DC RID: 732 RVA: 0x000894D0 File Offset: 0x00086CD0
	public static method __m2mep@?L_IntContBrightIntBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHI@Z;

	// Token: 0x040002DD RID: 733 RVA: 0x000894C0 File Offset: 0x00086CC0
	public static method __m2mep@?L_IntShiftBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0IIII@Z;

	// Token: 0x040002DE RID: 734 RVA: 0x0008BD70 File Offset: 0x00089570
	public static method __m2mep@??$L_SetMemory@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@H_K@Z;

	// Token: 0x040002DF RID: 735 RVA: 0x00045610 File Offset: 0x00043A10
	internal static $ArrayType$$$BY0DB@$$CB_W ??_C@_1GC@PBDHJJCF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAh?$AAa?$AAn?$AAg?$AAe?$AAH?$AAu?$AAe?$AAS?$AAa?$AAt?$AAu?$AAr?$AAa?$AAt?$AAi?$AAo?$AAn?$AAI?$AAn?$AAt?$AAe@;

	// Token: 0x040002E0 RID: 736 RVA: 0x0008BD60 File Offset: 0x00089560
	public static method __m2mep@??$NewArray@U_HSIDATA@@@LT_Namespace@@$$FYAPEAU_HSIDATA@@HPEB_WPEAU1@@Z;

	// Token: 0x040002E1 RID: 737 RVA: 0x0008BD50 File Offset: 0x00089550
	public static method __m2mep@??$DeleteArray@U_HSIDATA@@@LT_Namespace@@$$FYAXHPEA_WPEAU_HSIDATA@@@Z;

	// Token: 0x040002E2 RID: 738 RVA: 0x00045678 File Offset: 0x00043A78
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002E3 RID: 739 RVA: 0x0008BD40 File Offset: 0x00089540
	public static method __m2mep@??$NewSingle@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAPEAU_BITMAPHANDLE@@HPEA_WPEAU1@@Z;

	// Token: 0x040002E4 RID: 740 RVA: 0x0008BD30 File Offset: 0x00089530
	public static method __m2mep@??$NewArray@PEAU_BITMAPHANDLE@@@LT_Namespace@@$$FYAPEAPEAU_BITMAPHANDLE@@HPEB_WPEAPEAU1@@Z;

	// Token: 0x040002E5 RID: 741 RVA: 0x0008BD20 File Offset: 0x00089520
	public static method __m2mep@??$DeleteSingle@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXHPEA_WPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002E6 RID: 742 RVA: 0x0008BD10 File Offset: 0x00089510
	public static method __m2mep@??$DeleteArray@PEAU_BITMAPHANDLE@@@LT_Namespace@@$$FYAXHPEA_WPEAPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002E7 RID: 743 RVA: 0x000456C0 File Offset: 0x00043AC0
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@JGFFEKKM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAp?$AAl?$AAa?$AAc?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x040002E8 RID: 744 RVA: 0x0008BD00 File Offset: 0x00089500
	public static method __m2mep@??$NewArray@U_COLORREPLACE@@@LT_Namespace@@$$FYAPEAU_COLORREPLACE@@HPEB_WPEAU1@@Z;

	// Token: 0x040002E9 RID: 745 RVA: 0x0008BCF0 File Offset: 0x000894F0
	public static method __m2mep@??$DeleteArray@U_COLORREPLACE@@@LT_Namespace@@$$FYAXHPEA_WPEAU_COLORREPLACE@@@Z;

	// Token: 0x040002EA RID: 746 RVA: 0x00045710 File Offset: 0x00043B10
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@;

	// Token: 0x040002EB RID: 747 RVA: 0x00045760 File Offset: 0x00043B60
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@JLICJPIF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAT?$AAh?$AAr?$AAe?$AAs?$AAh?$AAo?$AAl?$AAd?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc@;

	// Token: 0x040002EC RID: 748 RVA: 0x0008BCE0 File Offset: 0x000894E0
	public static method __m2mep@??$NewArray@U_COMPDATA@@@LT_Namespace@@$$FYAPEAU_COMPDATA@@HPEB_WPEAU1@@Z;

	// Token: 0x040002ED RID: 749 RVA: 0x0008BCD0 File Offset: 0x000894D0
	public static method __m2mep@??$DeleteArray@U_COMPDATA@@@LT_Namespace@@$$FYAXHPEA_WPEAU_COMPDATA@@@Z;

	// Token: 0x040002EE RID: 750 RVA: 0x000457B0 File Offset: 0x00043BB0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@;

	// Token: 0x040002EF RID: 751 RVA: 0x0008BCC0 File Offset: 0x000894C0
	public static method __m2mep@??$NewArray@K@LT_Namespace@@$$FYAPEAKHPEB_WPEAK@Z;

	// Token: 0x040002F0 RID: 752 RVA: 0x0008BCB0 File Offset: 0x000894B0
	public static method __m2mep@??$NewArray@PEAUtagRGBQUAD@@@LT_Namespace@@$$FYAPEAPEAUtagRGBQUAD@@HPEB_WPEAPEAU1@@Z;

	// Token: 0x040002F1 RID: 753 RVA: 0x0008BCA0 File Offset: 0x000894A0
	public static method __m2mep@??$DeleteArray@K@LT_Namespace@@$$FYAXHPEA_WPEAK@Z;

	// Token: 0x040002F2 RID: 754 RVA: 0x0008BC90 File Offset: 0x00089490
	public static method __m2mep@??$NewArray@UtagRGBQUAD@@@LT_Namespace@@$$FYAPEAUtagRGBQUAD@@HPEB_WPEAU1@@Z;

	// Token: 0x040002F3 RID: 755 RVA: 0x0008BC80 File Offset: 0x00089480
	public static method __m2mep@??$DeleteArray@UtagRGBQUAD@@@LT_Namespace@@$$FYAXHPEA_WPEAUtagRGBQUAD@@@Z;

	// Token: 0x040002F4 RID: 756 RVA: 0x0008BC70 File Offset: 0x00089470
	public static method __m2mep@??$DeleteArray@PEAUtagRGBQUAD@@@LT_Namespace@@$$FYAXHPEA_WPEAPEAUtagRGBQUAD@@@Z;

	// Token: 0x040002F5 RID: 757 RVA: 0x000894B0 File Offset: 0x00086CB0
	public static method __m2mep@?MyGlobalFreePtr@?A0x419c7bbb@Color@ImageProcessing@Leadtools@@$$FYAXPEAX@Z;

	// Token: 0x040002F6 RID: 758 RVA: 0x0008BC60 File Offset: 0x00089460
	public static method __m2mep@??$L_CopyMemory@HH@LT_Namespace@@$$FYAXPEAHPEBH_K@Z;

	// Token: 0x040002F7 RID: 759 RVA: 0x00045810 File Offset: 0x00043C10
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@ICHHOKNK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F8 RID: 760 RVA: 0x0008BC50 File Offset: 0x00089450
	public static method __m2mep@??$L_CopyMemory@XE@LT_Namespace@@$$FYAXPEAXPEBE_K@Z;

	// Token: 0x040002F9 RID: 761 RVA: 0x00045870 File Offset: 0x00043C70
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@EHIFOKMP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002FA RID: 762 RVA: 0x000458D0 File Offset: 0x00043CD0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@PIKGEEA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002FB RID: 763 RVA: 0x00045930 File Offset: 0x00043D30
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@LKDOMFBJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002FC RID: 764 RVA: 0x0008BC40 File Offset: 0x00089440
	public static method __m2mep@??$L_SetMemory@I@LT_Namespace@@$$FYAXPEAIH_K@Z;

	// Token: 0x040002FD RID: 765 RVA: 0x00045990 File Offset: 0x00043D90
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@NLCHNDPN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002FE RID: 766 RVA: 0x000459F0 File Offset: 0x00043DF0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@BJOKMJNG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002FF RID: 767 RVA: 0x0008BC30 File Offset: 0x00089430
	public static method __m2mep@??$L_SetMemory@UtagCLRMAPDATAINT@@@LT_Namespace@@$$FYAXPEAUtagCLRMAPDATAINT@@H_K@Z;

	// Token: 0x04000300 RID: 768 RVA: 0x0008BC20 File Offset: 0x00089420
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x04000301 RID: 769 RVA: 0x00045A50 File Offset: 0x00043E50
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@PHFIOAIJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000302 RID: 770 RVA: 0x00045AB0 File Offset: 0x00043EB0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@MIPHJLDF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000303 RID: 771 RVA: 0x00045B10 File Offset: 0x00043F10
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@ICHGLHHB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000304 RID: 772 RVA: 0x00045B70 File Offset: 0x00043F70
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@PJPPHLPE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000305 RID: 773 RVA: 0x00045BD0 File Offset: 0x00043FD0
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@HNNHDHKN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000306 RID: 774 RVA: 0x0008BC10 File Offset: 0x00089410
	public static method __m2mep@??$L_CopyMemory@U_HSIDATA@@U1@@LT_Namespace@@$$FYAXPEAU_HSIDATA@@PEBU1@_K@Z;

	// Token: 0x04000307 RID: 775 RVA: 0x00045C20 File Offset: 0x00044020
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@LBEGOJBG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000308 RID: 776 RVA: 0x000894A0 File Offset: 0x00086CA0
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xca6dbcac@@$$J0YAHXZ;

	// Token: 0x04000309 RID: 777 RVA: 0x00045C80 File Offset: 0x00044080
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@BOIMIKNA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030A RID: 778 RVA: 0x0008BC00 File Offset: 0x00089400
	public static method __m2mep@??$L_SetMemory@PEAE@LT_Namespace@@$$FYAXPEAPEAEH_K@Z;

	// Token: 0x0400030B RID: 779 RVA: 0x00045CE0 File Offset: 0x000440E0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@FAPMOLAB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030C RID: 780 RVA: 0x0008BBF0 File Offset: 0x000893F0
	public static method __m2mep@??$L_SetMemory@H@LT_Namespace@@$$FYAXPEAHH_K@Z;

	// Token: 0x0400030D RID: 781 RVA: 0x00045D40 File Offset: 0x00044140
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@HODDLCHD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030E RID: 782 RVA: 0x00089490 File Offset: 0x00086C90
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x477bafbe@@$$J0YAHXZ;

	// Token: 0x0400030F RID: 783 RVA: 0x00045DA0 File Offset: 0x000441A0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@ELIOGBL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000310 RID: 784 RVA: 0x00045E00 File Offset: 0x00044200
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@KKOOBJFL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000311 RID: 785 RVA: 0x00045E60 File Offset: 0x00044260
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@GEFNOCOG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000312 RID: 786 RVA: 0x0008BBE0 File Offset: 0x000893E0
	public static method __m2mep@??$L_CopyMemory@_K_K@LT_Namespace@@$$FYAXPEA_KPEB_K_K@Z;

	// Token: 0x04000313 RID: 787 RVA: 0x00089480 File Offset: 0x00086C80
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0xbeb12391@@$$J0YAHXZ;

	// Token: 0x04000314 RID: 788 RVA: 0x00045EC0 File Offset: 0x000442C0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@CAINDJMH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000315 RID: 789 RVA: 0x00045F20 File Offset: 0x00044320
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@DAHJAOND@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000316 RID: 790 RVA: 0x0008BBD0 File Offset: 0x000893D0
	public static method __m2mep@??$L_SetMemory@UtagScanBitmap@@@LT_Namespace@@$$FYAXPEAUtagScanBitmap@@H_K@Z;

	// Token: 0x04000317 RID: 791 RVA: 0x00089470 File Offset: 0x00086C70
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x56fb525d@@$$J0YAHXZ;

	// Token: 0x04000318 RID: 792 RVA: 0x00045F80 File Offset: 0x00044380
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@GFDJMOLL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000319 RID: 793 RVA: 0x00045FE0 File Offset: 0x000443E0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@LNFMBIKJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031A RID: 794 RVA: 0x00089460 File Offset: 0x00086C60
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x0b9683d6@@$$J0YAHXZ;

	// Token: 0x0400031B RID: 795 RVA: 0x00046040 File Offset: 0x00044440
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@GIGGAJKG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031C RID: 796 RVA: 0x0008BBC0 File Offset: 0x000893C0
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x0400031D RID: 797 RVA: 0x00046090 File Offset: 0x00044490
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@JMOAGCMK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAc?$AAl?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031E RID: 798 RVA: 0x0008BBB0 File Offset: 0x000893B0
	public static method __m2mep@??$L_CopyMemory@U_SELCLR@@U1@@LT_Namespace@@$$FYAXPEAU_SELCLR@@PEBU1@_K@Z;

	// Token: 0x0400031F RID: 799 RVA: 0x000451F8 File Offset: 0x000435F8
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000320 RID: 800 RVA: 0x0008900C File Offset: 0x0008680C
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x04000321 RID: 801 RVA: 0x000451F0 File Offset: 0x000435F0
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000322 RID: 802 RVA: 0x00045200 File Offset: 0x00043600
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000323 RID: 803 RVA: 0x0008E8A0 File Offset: 0x0008C0A0
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000324 RID: 804 RVA: 0x00045210 File Offset: 0x00043610
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000325 RID: 805 RVA: 0x0008E8A8 File Offset: 0x0008C0A8
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x04000326 RID: 806 RVA: 0x00089008 File Offset: 0x00086808
	public static volatile uint __native_dllmain_reason;

	// Token: 0x04000327 RID: 807 RVA: 0x0008BD90 File Offset: 0x00089590
	public static nothrow_t nothrow;
}
