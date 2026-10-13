namespace No1.FaraBank.Api.Data.UserTypes;

using NHibernate;
using NHibernate.Engine;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;
using System;
using System.Globalization;

public class CultureInfoUserType : IUserType
{
	public SqlType[] SqlTypes => [SqlTypeFactory.GetString(50)];

	public Type ReturnedType => typeof(CultureInfo);

	public bool IsMutable => false;

	public object? NullSafeGet(
		System.Data.Common.DbDataReader rs,
		string[] names,
		ISessionImplementor session,
		object owner
	) {
		return NHibernateUtil.String.NullSafeGet(rs, names[0], session, owner) is not string value ? null : CultureInfo.GetCultureInfo(value);
	}

	public void NullSafeSet(
		System.Data.Common.DbCommand cmd,
		object value,
		int index,
		ISessionImplementor session
	) {
		NHibernateUtil.String.NullSafeSet(cmd, value is CultureInfo culture ? culture.Name : null, index, session);
	}

	public object DeepCopy(object value) => value;

	public object Replace(object original, object target, object owner) => original;

	public object Assemble(object cached, object owner) => cached;

	public object Disassemble(object value) => value;

	public new bool Equals(object x, object y) => ReferenceEquals(x, y) || (x is CultureInfo a && y is CultureInfo b && a.Name == b.Name);

	public int GetHashCode(object x) => x?.GetHashCode() ?? 0;
}