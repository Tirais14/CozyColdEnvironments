using CommunityToolkit.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace CCEnvs.Collections
{
    public struct InlinedList128<T> : IList<T>, IEquatable<InlinedList128<T>>
    {
        public struct Enumerator : IEnumerator<T>
        {
            private readonly InlinedList128<T> list;

            private int index;

            public T Current { get; private set; }

            readonly object IEnumerator.Current => Current!;

            public Enumerator(in InlinedList128<T> list)
            {
                index = -1;
                Current = default!;

                this.list = list;
            }

            public bool MoveNext()
            {
                if (++index >= list.count)
                    return false;

                Current = list[index];
                return true;
            }

            public readonly void Dispose() { }

            public void Reset() => index = -1;

            public readonly Enumerator GetEnumerator() => this;
        }

        [DataMember(Name = "item0")]
        private T? item0;
        [DataMember(Name = "item1")]
        private T? item1;
        [DataMember(Name = "item2")]
        private T? item2;
        [DataMember(Name = "item3")]
        private T? item3;
        [DataMember(Name = "item4")]
        private T? item4;
        [DataMember(Name = "item5")]
        private T? item5;
        [DataMember(Name = "item6")]
        private T? item6;
        [DataMember(Name = "item7")]
        private T? item7;
        [DataMember(Name = "item8")]
        private T? item8;
        [DataMember(Name = "item9")]
        private T? item9;
        [DataMember(Name = "item10")]
        private T? item10;
        [DataMember(Name = "item11")]
        private T? item11;
        [DataMember(Name = "item12")]
        private T? item12;
        [DataMember(Name = "item13")]
        private T? item13;
        [DataMember(Name = "item14")]
        private T? item14;
        [DataMember(Name = "item15")]
        private T? item15;
        [DataMember(Name = "item16")]
        private T? item16;
        [DataMember(Name = "item17")]
        private T? item17;
        [DataMember(Name = "item18")]
        private T? item18;
        [DataMember(Name = "item19")]
        private T? item19;
        [DataMember(Name = "item20")]
        private T? item20;
        [DataMember(Name = "item21")]
        private T? item21;
        [DataMember(Name = "item22")]
        private T? item22;
        [DataMember(Name = "item23")]
        private T? item23;
        [DataMember(Name = "item24")]
        private T? item24;
        [DataMember(Name = "item25")]
        private T? item25;
        [DataMember(Name = "item26")]
        private T? item26;
        [DataMember(Name = "item27")]
        private T? item27;
        [DataMember(Name = "item28")]
        private T? item28;
        [DataMember(Name = "item29")]
        private T? item29;
        [DataMember(Name = "item30")]
        private T? item30;
        [DataMember(Name = "item31")]
        private T? item31;
        [DataMember(Name = "item32")]
        private T? item32;
        [DataMember(Name = "item33")]
        private T? item33;
        [DataMember(Name = "item34")]
        private T? item34;
        [DataMember(Name = "item35")]
        private T? item35;
        [DataMember(Name = "item36")]
        private T? item36;
        [DataMember(Name = "item37")]
        private T? item37;
        [DataMember(Name = "item38")]
        private T? item38;
        [DataMember(Name = "item39")]
        private T? item39;
        [DataMember(Name = "item40")]
        private T? item40;
        [DataMember(Name = "item41")]
        private T? item41;
        [DataMember(Name = "item42")]
        private T? item42;
        [DataMember(Name = "item43")]
        private T? item43;
        [DataMember(Name = "item44")]
        private T? item44;
        [DataMember(Name = "item45")]
        private T? item45;
        [DataMember(Name = "item46")]
        private T? item46;
        [DataMember(Name = "item47")]
        private T? item47;
        [DataMember(Name = "item48")]
        private T? item48;
        [DataMember(Name = "item49")]
        private T? item49;
        [DataMember(Name = "item50")]
        private T? item50;
        [DataMember(Name = "item51")]
        private T? item51;
        [DataMember(Name = "item52")]
        private T? item52;
        [DataMember(Name = "item53")]
        private T? item53;
        [DataMember(Name = "item54")]
        private T? item54;
        [DataMember(Name = "item55")]
        private T? item55;
        [DataMember(Name = "item56")]
        private T? item56;
        [DataMember(Name = "item57")]
        private T? item57;
        [DataMember(Name = "item58")]
        private T? item58;
        [DataMember(Name = "item59")]
        private T? item59;
        [DataMember(Name = "item60")]
        private T? item60;
        [DataMember(Name = "item61")]
        private T? item61;
        [DataMember(Name = "item62")]
        private T? item62;
        [DataMember(Name = "item63")]
        private T? item63;
        [DataMember(Name = "item64")]
        private T? item64;
        [DataMember(Name = "item65")]
        private T? item65;
        [DataMember(Name = "item66")]
        private T? item66;
        [DataMember(Name = "item67")]
        private T? item67;
        [DataMember(Name = "item68")]
        private T? item68;
        [DataMember(Name = "item69")]
        private T? item69;
        [DataMember(Name = "item70")]
        private T? item70;
        [DataMember(Name = "item71")]
        private T? item71;
        [DataMember(Name = "item72")]
        private T? item72;
        [DataMember(Name = "item73")]
        private T? item73;
        [DataMember(Name = "item74")]
        private T? item74;
        [DataMember(Name = "item75")]
        private T? item75;
        [DataMember(Name = "item76")]
        private T? item76;
        [DataMember(Name = "item77")]
        private T? item77;
        [DataMember(Name = "item78")]
        private T? item78;
        [DataMember(Name = "item79")]
        private T? item79;
        [DataMember(Name = "item80")]
        private T? item80;
        [DataMember(Name = "item81")]
        private T? item81;
        [DataMember(Name = "item82")]
        private T? item82;
        [DataMember(Name = "item83")]
        private T? item83;
        [DataMember(Name = "item84")]
        private T? item84;
        [DataMember(Name = "item85")]
        private T? item85;
        [DataMember(Name = "item86")]
        private T? item86;
        [DataMember(Name = "item87")]
        private T? item87;
        [DataMember(Name = "item88")]
        private T? item88;
        [DataMember(Name = "item89")]
        private T? item89;
        [DataMember(Name = "item90")]
        private T? item90;
        [DataMember(Name = "item91")]
        private T? item91;
        [DataMember(Name = "item92")]
        private T? item92;
        [DataMember(Name = "item93")]
        private T? item93;
        [DataMember(Name = "item94")]
        private T? item94;
        [DataMember(Name = "item95")]
        private T? item95;
        [DataMember(Name = "item96")]
        private T? item96;
        [DataMember(Name = "item97")]
        private T? item97;
        [DataMember(Name = "item98")]
        private T? item98;
        [DataMember(Name = "item99")]
        private T? item99;
        [DataMember(Name = "item100")]
        private T? item100;
        [DataMember(Name = "item101")]
        private T? item101;
        [DataMember(Name = "item102")]
        private T? item102;
        [DataMember(Name = "item103")]
        private T? item103;
        [DataMember(Name = "item104")]
        private T? item104;
        [DataMember(Name = "item105")]
        private T? item105;
        [DataMember(Name = "item106")]
        private T? item106;
        [DataMember(Name = "item107")]
        private T? item107;
        [DataMember(Name = "item108")]
        private T? item108;
        [DataMember(Name = "item109")]
        private T? item109;
        [DataMember(Name = "item110")]
        private T? item110;
        [DataMember(Name = "item111")]
        private T? item111;
        [DataMember(Name = "item112")]
        private T? item112;
        [DataMember(Name = "item113")]
        private T? item113;
        [DataMember(Name = "item114")]
        private T? item114;
        [DataMember(Name = "item115")]
        private T? item115;
        [DataMember(Name = "item116")]
        private T? item116;
        [DataMember(Name = "item117")]
        private T? item117;
        [DataMember(Name = "item118")]
        private T? item118;
        [DataMember(Name = "item119")]
        private T? item119;
        [DataMember(Name = "item120")]
        private T? item120;
        [DataMember(Name = "item121")]
        private T? item121;
        [DataMember(Name = "item122")]
        private T? item122;
        [DataMember(Name = "item123")]
        private T? item123;
        [DataMember(Name = "item124")]
        private T? item124;
        [DataMember(Name = "item125")]
        private T? item125;
        [DataMember(Name = "item126")]
        private T? item126;
        [DataMember(Name = "item127")]
        private T? item127;

        [DataMember(Name = "count")]
        private int count;

        private List<T>? list;

        public T this[int index] {
            readonly get
            {
                if (index >= Length)
                    throw CC.ThrowHelper.IndexOutOfRangeException(index);

                return index switch
                {
                    0 => item0!,
                    1 => item1!,
                    2 => item2!,
                    3 => item3!,
                    4 => item4!,
                    5 => item5!,
                    6 => item6!,
                    7 => item7!,
                    8 => item8!,
                    9 => item9!,
                    10 => item10!,
                    11 => item11!,
                    12 => item12!,
                    13 => item13!,
                    14 => item14!,
                    15 => item15!,
                    16 => item16!,
                    17 => item17!,
                    18 => item18!,
                    19 => item19!,
                    20 => item20!,
                    21 => item21!,
                    22 => item22!,
                    23 => item23!,
                    24 => item24!,
                    25 => item25!,
                    26 => item26!,
                    27 => item27!,
                    28 => item28!,
                    29 => item29!,
                    30 => item30!,
                    31 => item31!,
                    32 => item32!,
                    33 => item33!,
                    34 => item34!,
                    35 => item35!,
                    36 => item36!,
                    37 => item37!,
                    38 => item38!,
                    39 => item39!,
                    40 => item40!,
                    41 => item41!,
                    42 => item42!,
                    43 => item43!,
                    44 => item44!,
                    45 => item45!,
                    46 => item46!,
                    47 => item47!,
                    48 => item48!,
                    49 => item49!,
                    50 => item50!,
                    51 => item51!,
                    52 => item52!,
                    53 => item53!,
                    54 => item54!,
                    55 => item55!,
                    56 => item56!,
                    57 => item57!,
                    58 => item58!,
                    59 => item59!,
                    60 => item60!,
                    61 => item61!,
                    62 => item62!,
                    63 => item63!,
                    64 => item64!,
                    65 => item65!,
                    66 => item66!,
                    67 => item67!,
                    68 => item68!,
                    69 => item69!,
                    70 => item70!,
                    71 => item71!,
                    72 => item72!,
                    73 => item73!,
                    74 => item74!,
                    75 => item75!,
                    76 => item76!,
                    77 => item77!,
                    78 => item78!,
                    79 => item79!,
                    80 => item80!,
                    81 => item81!,
                    82 => item82!,
                    83 => item83!,
                    84 => item84!,
                    85 => item85!,
                    86 => item86!,
                    87 => item87!,
                    88 => item88!,
                    89 => item89!,
                    90 => item90!,
                    91 => item91!,
                    92 => item92!,
                    93 => item93!,
                    94 => item94!,
                    95 => item95!,
                    96 => item96!,
                    97 => item97!,
                    98 => item98!,
                    99 => item99!,
                    100 => item100!,
                    101 => item101!,
                    102 => item102!,
                    103 => item103!,
                    104 => item104!,
                    105 => item105!,
                    106 => item106!,
                    107 => item107!,
                    108 => item108!,
                    109 => item109!,
                    110 => item110!,
                    111 => item111!,
                    112 => item112!,
                    113 => item113!,
                    114 => item114!,
                    115 => item115!,
                    116 => item116!,
                    117 => item117!,
                    118 => item118!,
                    119 => item119!,
                    120 => item120!,
                    121 => item121!,
                    122 => item122!,
                    123 => item123!,
                    124 => item124!,
                    125 => item125!,
                    126 => item126!,
                    127 => item127!,
                    int i when i > 127 && list is not null => list[i - 128],
                    _ => throw CC.ThrowHelper.IndexOutOfRangeException(index)
                };
            }
            set
            {
                switch (index)
                {
                    case 0:
                        item0 = value;
                        break;
                    case 1:
                        item1 = value;
                        break;
                    case 2:
                        item2 = value;
                        break;
                    case 3:
                        item3 = value;
                        break;
                    case 4:
                        item4 = value;
                        break;
                    case 5:
                        item5 = value;
                        break;
                    case 6:
                        item6 = value;
                        break;
                    case 7:
                        item7 = value;
                        break;
                    case 8:
                        item8 = value;
                        break;
                    case 9:
                        item9 = value;
                        break;
                    case 10:
                        item10 = value;
                        break;
                    case 11:
                        item11 = value;
                        break;
                    case 12:
                        item12 = value;
                        break;
                    case 13:
                        item13 = value;
                        break;
                    case 14:
                        item14 = value;
                        break;
                    case 15:
                        item15 = value;
                        break;
                    case 16:
                        item16 = value;
                        break;
                    case 17:
                        item17 = value;
                        break;
                    case 18:
                        item18 = value;
                        break;
                    case 19:
                        item19 = value;
                        break;
                    case 20:
                        item20 = value;
                        break;
                    case 21:
                        item21 = value;
                        break;
                    case 22:
                        item22 = value;
                        break;
                    case 23:
                        item23 = value;
                        break;
                    case 24:
                        item24 = value;
                        break;
                    case 25:
                        item25 = value;
                        break;
                    case 26:
                        item26 = value;
                        break;
                    case 27:
                        item27 = value;
                        break;
                    case 28:
                        item28 = value;
                        break;
                    case 29:
                        item29 = value;
                        break;
                    case 30:
                        item30 = value;
                        break;
                    case 31:
                        item31 = value;
                        break;
                    case 32:
                        item32 = value;
                        break;
                    case 33:
                        item33 = value;
                        break;
                    case 34:
                        item34 = value;
                        break;
                    case 35:
                        item35 = value;
                        break;
                    case 36:
                        item36 = value;
                        break;
                    case 37:
                        item37 = value;
                        break;
                    case 38:
                        item38 = value;
                        break;
                    case 39:
                        item39 = value;
                        break;
                    case 40:
                        item40 = value;
                        break;
                    case 41:
                        item41 = value;
                        break;
                    case 42:
                        item42 = value;
                        break;
                    case 43:
                        item43 = value;
                        break;
                    case 44:
                        item44 = value;
                        break;
                    case 45:
                        item45 = value;
                        break;
                    case 46:
                        item46 = value;
                        break;
                    case 47:
                        item47 = value;
                        break;
                    case 48:
                        item48 = value;
                        break;
                    case 49:
                        item49 = value;
                        break;
                    case 50:
                        item50 = value;
                        break;
                    case 51:
                        item51 = value;
                        break;
                    case 52:
                        item52 = value;
                        break;
                    case 53:
                        item53 = value;
                        break;
                    case 54:
                        item54 = value;
                        break;
                    case 55:
                        item55 = value;
                        break;
                    case 56:
                        item56 = value;
                        break;
                    case 57:
                        item57 = value;
                        break;
                    case 58:
                        item58 = value;
                        break;
                    case 59:
                        item59 = value;
                        break;
                    case 60:
                        item60 = value;
                        break;
                    case 61:
                        item61 = value;
                        break;
                    case 62:
                        item62 = value;
                        break;
                    case 63:
                        item63 = value;
                        break;
                    case 64:
                        item64 = value;
                        break;
                    case 65:
                        item65 = value;
                        break;
                    case 66:
                        item66 = value;
                        break;
                    case 67:
                        item67 = value;
                        break;
                    case 68:
                        item68 = value;
                        break;
                    case 69:
                        item69 = value;
                        break;
                    case 70:
                        item70 = value;
                        break;
                    case 71:
                        item71 = value;
                        break;
                    case 72:
                        item72 = value;
                        break;
                    case 73:
                        item73 = value;
                        break;
                    case 74:
                        item74 = value;
                        break;
                    case 75:
                        item75 = value;
                        break;
                    case 76:
                        item76 = value;
                        break;
                    case 77:
                        item77 = value;
                        break;
                    case 78:
                        item78 = value;
                        break;
                    case 79:
                        item79 = value;
                        break;
                    case 80:
                        item80 = value;
                        break;
                    case 81:
                        item81 = value;
                        break;
                    case 82:
                        item82 = value;
                        break;
                    case 83:
                        item83 = value;
                        break;
                    case 84:
                        item84 = value;
                        break;
                    case 85:
                        item85 = value;
                        break;
                    case 86:
                        item86 = value;
                        break;
                    case 87:
                        item87 = value;
                        break;
                    case 88:
                        item88 = value;
                        break;
                    case 89:
                        item89 = value;
                        break;
                    case 90:
                        item90 = value;
                        break;
                    case 91:
                        item91 = value;
                        break;
                    case 92:
                        item92 = value;
                        break;
                    case 93:
                        item93 = value;
                        break;
                    case 94:
                        item94 = value;
                        break;
                    case 95:
                        item95 = value;
                        break;
                    case 96:
                        item96 = value;
                        break;
                    case 97:
                        item97 = value;
                        break;
                    case 98:
                        item98 = value;
                        break;
                    case 99:
                        item99 = value;
                        break;
                    case 100:
                        item100 = value;
                        break;
                    case 101:
                        item101 = value;
                        break;
                    case 102:
                        item102 = value;
                        break;
                    case 103:
                        item103 = value;
                        break;
                    case 104:
                        item104 = value;
                        break;
                    case 105:
                        item105 = value;
                        break;
                    case 106:
                        item106 = value;
                        break;
                    case 107:
                        item107 = value;
                        break;
                    case 108:
                        item108 = value;
                        break;
                    case 109:
                        item109 = value;
                        break;
                    case 110:
                        item110 = value;
                        break;
                    case 111:
                        item111 = value;
                        break;
                    case 112:
                        item112 = value;
                        break;
                    case 113:
                        item113 = value;
                        break;
                    case 114:
                        item114 = value;
                        break;
                    case 115:
                        item115 = value;
                        break;
                    case 116:
                        item116 = value;
                        break;
                    case 117:
                        item117 = value;
                        break;
                    case 118:
                        item118 = value;
                        break;
                    case 119:
                        item119 = value;
                        break;
                    case 120:
                        item120 = value;
                        break;
                    case 121:
                        item121 = value;
                        break;
                    case 122:
                        item122 = value;
                        break;
                    case 123:
                        item123 = value;
                        break;
                    case 124:
                        item124 = value;
                        break;
                    case 125:
                        item125 = value;
                        break;
                    case 126:
                        item126 = value;
                        break;
                    case 127:
                        item127 = value;
                        break;
                    case int i when i > 127:
                        list ??= new List<T>();
                        list[i - 128] = value;
                        break;
                    default:
                        throw CC.ThrowHelper.IndexOutOfRangeException(index);
                }
            }
        }

        public readonly int Length => 128 + (list is not null ? list.Count : 0);
        public readonly int Count => count;
        public readonly int Capacity => 128 + (list is not null ? list.Capacity : 0);
        public readonly bool IsInlined => list is null;

        readonly bool ICollection<T>.IsReadOnly => false;

        readonly int ICollection<T>.Count => count;

        public static bool operator ==(InlinedList128<T> left, InlinedList128<T> right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(InlinedList128<T> left, InlinedList128<T> right)
        {
            return !(left == right);
        }

        public static implicit operator InlinedList128<T>(T item)
        {
            return new InlinedList128<T>()
            {
                item
            };
        }

        public void Add(T item)
        {
            this[count++] = item;
        }

        public bool AddIfNotContains(T item)
        {
            if (Contains(item))
                return false;

            Add(item);
            return true;
        }

        public void Clear()
        {
            item0 = default;
            item1 = default;
            item2 = default;
            item3 = default;
            item4 = default;
            item5 = default;
            item6 = default;
            item7 = default;
            item8 = default;
            item9 = default;
            item10 = default;
            item11 = default;
            item12 = default;
            item13 = default;
            item14 = default;
            item15 = default;
            item16 = default;
            item17 = default;
            item18 = default;
            item19 = default;
            item20 = default;
            item21 = default;
            item22 = default;
            item23 = default;
            item24 = default;
            item25 = default;
            item26 = default;
            item27 = default;
            item28 = default;
            item29 = default;
            item30 = default;
            item31 = default;
            item32 = default;
            item33 = default;
            item34 = default;
            item35 = default;
            item36 = default;
            item37 = default;
            item38 = default;
            item39 = default;
            item40 = default;
            item41 = default;
            item42 = default;
            item43 = default;
            item44 = default;
            item45 = default;
            item46 = default;
            item47 = default;
            item48 = default;
            item49 = default;
            item50 = default;
            item51 = default;
            item52 = default;
            item53 = default;
            item54 = default;
            item55 = default;
            item56 = default;
            item57 = default;
            item58 = default;
            item59 = default;
            item60 = default;
            item61 = default;
            item62 = default;
            item63 = default;
            item64 = default;
            item65 = default;
            item66 = default;
            item67 = default;
            item68 = default;
            item69 = default;
            item70 = default;
            item71 = default;
            item72 = default;
            item73 = default;
            item74 = default;
            item75 = default;
            item76 = default;
            item77 = default;
            item78 = default;
            item79 = default;
            item80 = default;
            item81 = default;
            item82 = default;
            item83 = default;
            item84 = default;
            item85 = default;
            item86 = default;
            item87 = default;
            item88 = default;
            item89 = default;
            item90 = default;
            item91 = default;
            item92 = default;
            item93 = default;
            item94 = default;
            item95 = default;
            item96 = default;
            item97 = default;
            item98 = default;
            item99 = default;
            item100 = default;
            item101 = default;
            item102 = default;
            item103 = default;
            item104 = default;
            item105 = default;
            item106 = default;
            item107 = default;
            item108 = default;
            item109 = default;
            item110 = default;
            item111 = default;
            item112 = default;
            item113 = default;
            item114 = default;
            item115 = default;
            item116 = default;
            item117 = default;
            item118 = default;
            item119 = default;
            item120 = default;
            item121 = default;
            item122 = default;
            item123 = default;
            item124 = default;
            item125 = default;
            item126 = default;
            item127 = default;
            list?.Clear();

            count = 0;
        }

        public readonly bool Contains(T item)
        {
            return IndexOf(item) != -1;
        }

        public readonly void CopyTo(T[] array, int arrayIndex)
        {
            Guard.IsNotNull(array);
            var count = Count;

            if (arrayIndex < 0 || arrayIndex > array.Length)
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            if (array.Length - arrayIndex < count)
                throw new ArgumentException("Not enough space in array");

            for (int i = 0; i < count; i++)
                array[arrayIndex + i] = this[i];
        }

        public readonly int IndexOf(T item)
        {
            var count = Count;

            for (int i = 0; i < count; i++)
                if (EqualityComparer<T>.Default.Equals(this[i], item))
                    return i;

            return -1;
        }

        public void Insert(int index, T item)
        {
            var count = Count;

            if (index < 0 || index > count)
                throw CC.ThrowHelper.IndexOutOfRangeException(index);

            for (int i = count - 1; i >= index; i--)
                this[i + 1] = this[i];

            count++;
            this[index] = item;
        }

        public void RemoveAt(int index)
        {
            var count = Count;

            if (index >= count || index <= -1)
                throw CC.ThrowHelper.IndexOutOfRangeException(index);

            if (index != count - 1)
            {
                for (int i = index + 1; i < count; i++)
                    this[i - 1] = this[i];

                this[--count] = default!;
            }
            else
            {
                this[index] = default!;
                count--;
            }
        }

        public bool Remove(T item)
        {
            int itemIdx = IndexOf(item);

            if (itemIdx == -1)
                return false;

            RemoveAt(itemIdx);
            return true;
        }

        public readonly override bool Equals(object? obj)
        {
            return obj is InlinedList128<T> list && Equals(list);
        }

        public readonly bool Equals(InlinedList128<T> other)
        {
            var count = Count;

            if (count != other.count)
                return false;

            for (int i = 0; i < count; i++)
                if (!EqualityComparer<T?>.Default.Equals(this[i], other[i]))
                    return false;

            return true;
        }

        public readonly override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(item0);
            hash.Add(item1);
            hash.Add(item2);
            hash.Add(item3);
            hash.Add(item4);
            hash.Add(item5);
            hash.Add(item6);
            hash.Add(item7);
            hash.Add(item8);
            hash.Add(item9);
            hash.Add(item10);
            hash.Add(item11);
            hash.Add(item12);
            hash.Add(item13);
            hash.Add(item14);
            hash.Add(item15);
            hash.Add(item16);
            hash.Add(item17);
            hash.Add(item18);
            hash.Add(item19);
            hash.Add(item20);
            hash.Add(item21);
            hash.Add(item22);
            hash.Add(item23);
            hash.Add(item24);
            hash.Add(item25);
            hash.Add(item26);
            hash.Add(item27);
            hash.Add(item28);
            hash.Add(item29);
            hash.Add(item30);
            hash.Add(item31);
            hash.Add(item32);
            hash.Add(item33);
            hash.Add(item34);
            hash.Add(item35);
            hash.Add(item36);
            hash.Add(item37);
            hash.Add(item38);
            hash.Add(item39);
            hash.Add(item40);
            hash.Add(item41);
            hash.Add(item42);
            hash.Add(item43);
            hash.Add(item44);
            hash.Add(item45);
            hash.Add(item46);
            hash.Add(item47);
            hash.Add(item48);
            hash.Add(item49);
            hash.Add(item50);
            hash.Add(item51);
            hash.Add(item52);
            hash.Add(item53);
            hash.Add(item54);
            hash.Add(item55);
            hash.Add(item56);
            hash.Add(item57);
            hash.Add(item58);
            hash.Add(item59);
            hash.Add(item60);
            hash.Add(item61);
            hash.Add(item62);
            hash.Add(item63);
            hash.Add(item64);
            hash.Add(item65);
            hash.Add(item66);
            hash.Add(item67);
            hash.Add(item68);
            hash.Add(item69);
            hash.Add(item70);
            hash.Add(item71);
            hash.Add(item72);
            hash.Add(item73);
            hash.Add(item74);
            hash.Add(item75);
            hash.Add(item76);
            hash.Add(item77);
            hash.Add(item78);
            hash.Add(item79);
            hash.Add(item80);
            hash.Add(item81);
            hash.Add(item82);
            hash.Add(item83);
            hash.Add(item84);
            hash.Add(item85);
            hash.Add(item86);
            hash.Add(item87);
            hash.Add(item88);
            hash.Add(item89);
            hash.Add(item90);
            hash.Add(item91);
            hash.Add(item92);
            hash.Add(item93);
            hash.Add(item94);
            hash.Add(item95);
            hash.Add(item96);
            hash.Add(item97);
            hash.Add(item98);
            hash.Add(item99);
            hash.Add(item100);
            hash.Add(item101);
            hash.Add(item102);
            hash.Add(item103);
            hash.Add(item104);
            hash.Add(item105);
            hash.Add(item106);
            hash.Add(item107);
            hash.Add(item108);
            hash.Add(item109);
            hash.Add(item110);
            hash.Add(item111);
            hash.Add(item112);
            hash.Add(item113);
            hash.Add(item114);
            hash.Add(item115);
            hash.Add(item116);
            hash.Add(item117);
            hash.Add(item118);
            hash.Add(item119);
            hash.Add(item120);
            hash.Add(item121);
            hash.Add(item122);
            hash.Add(item123);
            hash.Add(item124);
            hash.Add(item125);
            hash.Add(item126);
            hash.Add(item127);
            hash.Add(count);
            hash.Add(list);

            return hash.ToHashCode();
        }

        public readonly override string ToString()
        {
            return this.SequenceToString();
        }

        public readonly IEnumerator<T> GetEnumerator() => new Enumerator(this);
        readonly IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
