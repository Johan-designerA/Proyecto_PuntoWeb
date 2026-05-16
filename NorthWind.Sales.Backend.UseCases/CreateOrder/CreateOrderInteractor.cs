namespace NorthWind.Sales.Backend.UseCases.CreateOrder;

/// <summary>
/// El código de la clase "CreateOrderInteractor" recibe los servicios (clases, interfaces) mediante
/// inyección de dependencias a través del constructor.
/// </summary>
/// <param name="ouputPort"></param>
/// <param name="repository"></param>
internal class CreateOrderInteractor(
    ICreateOrderOuputPort ouputPort, 
    ICommandsRepository repository, 
    IModelValidatorHub<CreateOrderDto> modelValidatorHub,
    IDomainEventHub<SpecialOrderCreatedEvent> domainEventHub,
    IDomainLogger domainLogger,IDomainTransaction domainTransaction,
    IUserService userService
    ) : ICreateOrderInputPort
{
    public async Task Handle(CreateOrderDto orderDto)
    {
        GuardUser.AgainstUnauthenticated(userService);

        await GuardModel.AgainstNotValid(modelValidatorHub, orderDto);

        // LOG de Inicio
        await domainLogger.LogInformation(new DomainLog(
            information: CreateOrderMessages.StartingPurchaseOrderCreation,
            userName: userService.UserName,
            accion: "Iniciando Creación de Orden"
            ));

        //  Transformar de Dto a Agreggate
        // Permite crear un objeto de tipo: OrderAggregate a partir de los datos
        // de entrada que recibe como parametro en Dto (CreateOrderDto)
        OrderAggregate Order = OrderAggregate.From(orderDto);

        try
        {
            // Iniciar la transacción
            domainTransaction.BeginTransaction();

            // Crear la orden
            // ICommandsRepository//insert
            await repository.CreateOrder(Order);

            //  IUnitOfWork
            //  Realizar la persistencia de los datos
            await repository.SaveChanges();

            // LOG de éxito
            await domainLogger.LogInformation(
                new DomainLog(
                    information: string.Format(CreateOrderMessages.PurchaseOrderCreatedTemplate, Order.Id),
                    userName: userService.UserName,
                    accion: "Orden Persistida"
                ));

            // Regresar el id de la orden por medio de la invocación método "Handle" del OutputPort
            // 
            await ouputPort.Handle(Order);

            if (new SpecialOrderSpecification().IsSatisfiedBy(Order))
            {
                await domainEventHub.Raise(
                new SpecialOrderCreatedEvent(
                Order.Id, Order.OrderDetails.Count));
            }
            // Aceptar la transacción
            domainTransaction.CommitTransaction();
        }
        catch (Exception ex)
        {
            // Cancelar la transacción
            domainTransaction.RollbackTransaction();
            string Information = string.Format(CreateOrderMessages.OrderCreationCancelledTemplate, Order.Id);
            // LOG de Error
            await domainLogger.LogInformation(new DomainLog(
                information: Information,
                userName: userService.UserName,
                accion: "Rollback por Error",
                error: ex.Message // Aquí viaja el detalle técnico del fallo
            ));
            throw;
        }
    }
}


// Sin utilizar: Constructores primarios
//internal class CreateOrderInteractor : ICreateOrderInputPort
//{
// private ICreateOrderOuputPort ouputPort;
//private ICommandsRepository repository;

// Esto estuliza inyección de dependencias por Constructor
//internal CreateOrderInteractor(ICreateOrderOuputPort ouputPort, ICommandsRepository repository)
//{
//    this.ouputPort = ouputPort;
//    this.repository = repository;
//}

//public async Task Handle(CreateOrderDto orderDto)
//{
//    //  Transformar de Dto a Agreggate
//    OrderAggregate Order = OrderAggregate.From(orderDto);

//    // Crear la orden
//    // ICommandsRepository
//    await repository.CreateOrder(Order);

//    //  IUnitOfWork
//    await repository.SaveChanges();

//    // Regresar el id de la orden al OutputPort
//    await ouputPort.Handle(Order);
//}
//}
