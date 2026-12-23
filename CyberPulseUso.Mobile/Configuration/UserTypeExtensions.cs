using CyberPulseUso.Shared.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CyberPulseUso.Mobile.Configuration;

public static class UserTypeExtensions
{
    public static string GetDisplayName(this UserType value)
    {
        var member = typeof(UserType).GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.GetName() ?? value.ToString();
    }
}