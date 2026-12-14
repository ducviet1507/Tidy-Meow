using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	[DebuggerDisplay("{ToString(),nq}")]
	public sealed class JellyPassSpecialOfferData : IMessage<JellyPassSpecialOfferData>, IMessage, IEquatable<JellyPassSpecialOfferData>, IDeepCloneable<JellyPassSpecialOfferData>, IBufferMessage
	{
		private static readonly MessageParser<JellyPassSpecialOfferData> _parser;

		private UnknownFieldSet _unknownFields;

		public const int SpecialOfferIdFieldNumber = 1;

		private long specialOfferId_;

		public const int WinProgressFieldNumber = 2;

		private long winProgress_;

		public const int FreeClaimedStepsFieldNumber = 3;

		private static readonly FieldCodec<bool> _repeated_freeClaimedSteps_codec;

		private readonly RepeatedField<bool> freeClaimedSteps_;

		public const int PaidClaimedStepsFieldNumber = 4;

		private static readonly FieldCodec<bool> _repeated_paidClaimedSteps_codec;

		private readonly RepeatedField<bool> paidClaimedSteps_;

		public const int IsPurchasedFieldNumber = 5;

		private bool isPurchased_;

		public const int BonusSafeRewardClaimedFieldNumber = 6;

		private bool bonusSafeRewardClaimed_;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageParser<JellyPassSpecialOfferData> Parser => null;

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
		public long WinProgress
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
		public RepeatedField<bool> FreeClaimedSteps => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public RepeatedField<bool> PaidClaimedSteps => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public bool IsPurchased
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
		public bool BonusSafeRewardClaimed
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
		public JellyPassSpecialOfferData()
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public JellyPassSpecialOfferData(JellyPassSpecialOfferData other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public JellyPassSpecialOfferData Clone()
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
		public bool Equals(JellyPassSpecialOfferData other)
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
		public void MergeFrom(JellyPassSpecialOfferData other)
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
