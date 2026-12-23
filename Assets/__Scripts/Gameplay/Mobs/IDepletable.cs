using System;

public interface IDepletable
{
    event Action Depleted;
}