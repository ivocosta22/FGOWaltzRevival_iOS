using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public static class CriAtomPlugin
{
	public delegate ulong CallbackFromNativeDelegate(IntPtr ptr1);

	private static int initializationCount;

	private static List<IntPtr> effectInterfaceList;

	private static bool isConfigured;

	private static float timeSinceStartup;

	private static CriWare.CpuUsage cpuUsage;

	private static int CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT;

	private static ushort CRIATOMPARAMETER2_ID_INVALID;

	private static ulong temporalStorage;

	public static bool isInitialized
	{
		get
		{
			return false;
		}
	}

	public static void Log(string log)
	{
	}

	public static bool GetAudioEffectInterfaceList(out List<IntPtr> effect_interface_list)
	{
		effect_interface_list = null;
		return false;
	}

	private static IntPtr GetSpatializerCoreInterfaceFromAtomOculusAudioBridge()
	{
		return (IntPtr)0;
	}

	public static void SetConfigParameters(int max_virtual_voices, int max_voice_limit_groups, int max_categories, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int num_buses, bool vr_mode)
	{
	}

	public static void SetConfigAdditionalParameters_PC(long buffering_time_pc)
	{
	}

	public static void SetConfigAdditionalParameters_LINUX(CriAtomConfig.LinuxOutput output)
	{
	}

	public static void SetConfigAdditionalParameters_IOS(uint buffering_time_ios, bool override_ipod_music_ios)
	{
	}

	public static void SetConfigAdditionalParameters_ANDROID(int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool use_fast_mixer)
	{
	}

	public static void SetConfigAdditionalParameters_VITA(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, int num_mana_decoders)
	{
	}

	public static void SetConfigAdditionalParameters_PS4(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices)
	{
	}

	public static void SetConfigAdditionalParameters_WEBGL(int num_webaudio_voices)
	{
	}

	public static void SetMaxSamplingRateForStandardVoicePool(int sampling_rate_for_memory, int sampling_rate_for_streaming)
	{
	}

	public static int GetRequiredMaxVirtualVoices(CriAtomConfig atomConfig)
	{
		return 0;
	}

	public static void InitializeLibrary()
	{
	}

	public static bool IsLibraryInitialized()
	{
		return false;
	}

	public static void FinalizeLibrary()
	{
	}

	public static void Pause(bool pause)
	{
	}

	public static CriWare.CpuUsage GetCpuUsage()
	{
		return default(CriWare.CpuUsage);
	}

	public static ushort GetLoopCountParameterId()
	{
		return 0;
	}

	public static void DecryptAcb(IntPtr acb_hn, ulong key, ulong nonce)
	{
	}

	private static ulong CallbackFromNative(IntPtr ptr1)
	{
		return 0uL;
	}

	[PreserveSig]
	private static extern void CRIWARECF844BF2(int max_virtual_voices, int max_voice_limit_groups, int max_categories, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int num_buses, bool use_ambisonics, IntPtr spatializer_core_interface);

	[PreserveSig]
	private static extern void CRIWAREA488071D(long buffering_time_pc);

	[PreserveSig]
	private static extern void CRIWARED5F9F6BA(int output);

	[PreserveSig]
	private static extern void CRIWARED811A639(uint buffering_time_ios, bool override_ipod_music_ios);

	[PreserveSig]
	private static extern void CRIWAREA5BB5FA6(int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool apply_hw_property);

	[PreserveSig]
	private static extern void criAtomUnity_ApplyHardwareProperty_ANDROID(IntPtr android_context);

	[PreserveSig]
	private static extern void CRIWAREA4B00AC3();

	[PreserveSig]
	public static extern bool CRIWARE3F266E57();

	[PreserveSig]
	private static extern void CRIWARED210699A();

	[PreserveSig]
	private static extern void CRIWAREBEE6E504(bool pause);

	[PreserveSig]
	public static extern uint CRIWARE9A240609();

	[PreserveSig]
	public static extern void CRIWAREC7716020(int code);

	[PreserveSig]
	public static extern void CRIWAREB7275AD5(IntPtr cbfunc, string separator_string);

	[PreserveSig]
	public static extern void CRIWARE6ED0E9C8();

	[PreserveSig]
	public static extern void CRIWARE488451A3(IntPtr cbfunc);

	[PreserveSig]
	public static extern void CRIWARED81F3597();

	[PreserveSig]
	private static extern void CRIWARE88FC8CD0(int sampling_rate_for_memory, int sampling_rate_for_streaming);

	[PreserveSig]
	public static extern void CRIWARE4E36730F();

	[PreserveSig]
	public static extern void CRIWAREF498208E();

	[PreserveSig]
	public static extern void CRIWARE86280B26(IntPtr acb_hn, CallbackFromNativeDelegate func, IntPtr obj);

	[PreserveSig]
	public static extern ushort CRIWARECA140BA3(int id);
}
