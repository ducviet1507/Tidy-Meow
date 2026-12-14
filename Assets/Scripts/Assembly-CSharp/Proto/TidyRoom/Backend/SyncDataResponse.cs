using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	[DebuggerDisplay("{ToString(),nq}")]
	public sealed class SyncDataResponse : IMessage<SyncDataResponse>, IMessage, IEquatable<SyncDataResponse>, IDeepCloneable<SyncDataResponse>, IBufferMessage
	{
		private static readonly MessageParser<SyncDataResponse> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private long level_;

		public const int InventoryFieldNumber = 2;

		private Inventory inventory_;

		public const int PairsFieldNumber = 3;

		private static readonly FieldCodec<KVP> _repeated_pairs_codec;

		private readonly RepeatedField<KVP> pairs_;

		public const int PurchasesFieldNumber = 4;

		private static readonly FieldCodec<PurchaseData> _repeated_purchases_codec;

		private readonly RepeatedField<PurchaseData> purchases_;

		public const int FirstTryWinCountFieldNumber = 5;

		private long firstTryWinCount_;

		public const int SocialSignInDataFieldNumber = 6;

		private static readonly MapField<string, string>.Codec _map_socialSignInData_codec;

		private readonly MapField<string, string> socialSignInData_;

		public const int MarketingFieldNumber = 7;

		private Marketing marketing_;

		public const int AdStatsFieldNumber = 8;

		private AdStats adStats_;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageParser<SyncDataResponse> Parser => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageDescriptor Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		MessageDescriptor IMessage.Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long Level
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
		public Inventory Inventory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public RepeatedField<KVP> Pairs => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public RepeatedField<PurchaseData> Purchases => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long FirstTryWinCount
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
		public MapField<string, string> SocialSignInData => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public Marketing Marketing
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public AdStats AdStats
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public SyncDataResponse()
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public SyncDataResponse(SyncDataResponse other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public SyncDataResponse Clone()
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
		public bool Equals(SyncDataResponse other)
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
		public void MergeFrom(SyncDataResponse other)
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
