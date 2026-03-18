using System;
using PacmanR.Router.Packager.Abstraction;

namespace PacmanR.Router.Delivery.Abstraction;

public interface IDelivery
{
    public Task DeliverAsync(Package package);
    string CourierKey();
}
