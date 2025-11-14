using MassTransit;
using System;
using System.Threading.Tasks;

namespace Modules.Orders.Orders.Infrastructure.Messaging {
    public class OrderState : SagaStateMachineInstance {
        public Guid CorrelationId { get; set; }
        public string CurrentState { get; set; }
        public Guid OrderId { get; set; }
    }

    public class OrderSaga : MassTransitStateMachine<OrderState> {
        public State Submitted { get; private set; }
        public State Completed { get; private set; }

        public Event<OrderCreatedEvent> OrderCreated { get; private set; }
        public Event<OrderCompletedEvent> OrderCompleted { get; private set; }

        public OrderSaga() {
            InstanceState(x => x.CurrentState);

            Event(() => OrderCreated, x => x.CorrelateById(context => context.Message.OrderId));
            Event(() => OrderCompleted, x => x.CorrelateById(context => context.Message.OrderId));

            Initially(
                When(OrderCreated)
                    .Then(context => context.Instance.OrderId = context.Data.OrderId)
                    .TransitionTo(Submitted)
            );

            During(Submitted,
                When(OrderCompleted)
                    .TransitionTo(Completed)
            );
        }
    }

    public class OrderCompletedEvent {
        public Guid OrderId { get; set; }
    }
}
