using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	[DebuggerDisplay("{ToString(),nq}")]
	public sealed class DailyGiftLiveopsData : IMessage<DailyGiftLiveopsData>, IMessage, IEquatable<DailyGiftLiveopsData>, IDeepCloneable<DailyGiftLiveopsData>, IBufferMessage
	{
		private static readonly MessageParser<DailyGiftLiveopsData> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LiveopsIdFieldNumber = 1;

		private long liveopsId_;

		public const int ClaimedFieldNumber = 2;

		private bool claimed_;

		public const int ClaimedCardIndexFieldNumber = 3;

		private long claimedCardIndex_;

		public const int ClaimedRewardFieldNumber = 4;

		private static readonly FieldCodec<EventReward> _repeated_claimedReward_codec;

		private readonly RepeatedField<EventReward> claimedReward_;

		public const int ClaimTimeFieldNumber = 5;

		private long claimTime_;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageParser<DailyGiftLiveopsData> Parser => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageDescriptor Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		MessageDescriptor IMessage.Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long LiveopsId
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
		public bool Claimed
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
		public long ClaimedCardIndex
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
		public RepeatedField<EventReward> ClaimedReward => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long ClaimTime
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
		public DailyGiftLiveopsData()
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public DailyGiftLiveopsData(DailyGiftLiveopsData other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public DailyGiftLiveopsData Clone()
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
		public bool Equals(DailyGiftLiveopsData other)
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
		public void MergeFrom(DailyGiftLiveopsData other)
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
