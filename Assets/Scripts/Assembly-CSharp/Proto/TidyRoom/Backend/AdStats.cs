using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	[DebuggerDisplay("{ToString(),nq}")]
	public sealed class AdStats : IMessage<AdStats>, IMessage, IEquatable<AdStats>, IDeepCloneable<AdStats>, IBufferMessage
	{
		private static readonly MessageParser<AdStats> _parser;

		private UnknownFieldSet _unknownFields;

		public const int PlacementsFieldNumber = 1;

		private static readonly MapField<string, AdPlacementStats>.Codec _map_placements_codec;

		private readonly MapField<string, AdPlacementStats> placements_;

		public const int UpdatedAtFieldNumber = 2;

		private long updatedAt_;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageParser<AdStats> Parser => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageDescriptor Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		MessageDescriptor IMessage.Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public MapField<string, AdPlacementStats> Placements => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public long UpdatedAt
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
		public AdStats()
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public AdStats(AdStats other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public AdStats Clone()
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
		public bool Equals(AdStats other)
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
		public void MergeFrom(AdStats other)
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
