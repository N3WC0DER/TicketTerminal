using System;
using System.Collections.Generic;
using System.Text;

namespace TicketTerminal
{
    internal class TicketTerminal
    {
        private enum States
        {
            S1, S2, S3
        }

        private States State { get; set; } = States.S1;

        private TicketDatabase _ticketDatabase = new();

        private Ticket? _ticket = null;

        public (int, String) Step(String? input)
        {
            switch (State)
            {
                case States.S1:
                    State = States.S2;
                    return (0, "Проверка данных");

                case States.S2:
                    _ticket = _ticketDatabase.Tickets.Find(ticket => ticket.order == input);
                    if (_ticket == null)
                    {
                        State = States.S1;
                        return (1, "Заказ не существует");
                    }
                    else
                    {
                        State = States.S3;
                        return (0, "Данные проверены. Билет действителен.");
                    }

                case States.S3:
                    if (_ticket?.passport != input)
                    {
                        State = States.S1;
                        _ticket = null;
                        return (1, "Паспорт не совпадает");
                    }
                    else
                    {
                        State = States.S1;
                        _ticket = null;
                        return (0, "Печать билета.");
                    }
                    
                default:
                    throw new InvalidOperationException("Недопустимое состояние.");
            }
        }
    }
}
