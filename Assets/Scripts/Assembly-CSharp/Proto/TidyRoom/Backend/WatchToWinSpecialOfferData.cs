using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	[DebuggerDisplay("{ToString(),nq}")]
	public sealed class WatchToWinSpecialOfferData : IMessage<WatchToWinSpecialOfferData>, IMessage, IEquatable<WatchToWinSpecialOfferData>, IDeepCloneable<WatchToWinSpecialOfferData>, IBufferMessage
	{
		private static readonly MessageParser<WatchToWinSpecialOfferData> _parser;

		private UnknownFieldSet _unknownFields;

		public const int SpecialOfferIdFieldNumber = 1;

		private long specialOfferId_;

		public const int EligibilityStartTimeFieldNumber = 2;

		private long eligibilityStartTime_;

		public const int IsExpiredAfterShownFieldNumber = 3;

		private bool isExpiredAfterShown_;

		public const int AdsWatchedFieldNumber = 4;

		private long adsWatched_;

		public const int GrantedStagesFieldNumber = 5;

		private static readonly FieldCodec<bool> _repeated_grantedStages_codec;

		private readonly RepeatedField<bool> grantedStages_;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageParser<WatchToWinSpecialOfferData> Parser => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageDescriptor Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		MessageDescriptor IMessage.Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long SpecialOfferId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long EligibilityStartTime
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public bool IsExpiredAfterShown
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long AdsWatched
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public RepeatedField<bool> GrantedStages => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public WatchToWinSpecialOfferData()
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public WatchToWinSpecialOfferData(WatchToWinSpecialOfferData other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public WatchToWinSpecialOfferData Clone()
		{
			return null;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public override bool Equals(object other)
		{
			return false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public bool Equals(WatchToWinSpecialOfferData other)
		{
			return false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public override int GetHashCode()
		{
			return 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public override string ToString()
		{
			return null;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public void WriteTo(CodedOutputStream output)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public int CalculateSize()
		{
			return 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public void MergeFrom(WatchToWinSpecialOfferData other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public void MergeFrom(CodedInputStream input)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
		}
	}
}
