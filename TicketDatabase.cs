using System;
using System.Collections.Generic;
using System.Text;

namespace TicketTerminal
{
    public class TicketDatabase
    {
        public List<Ticket> Tickets { get; } = new(
            [
                new Ticket("1234567890", "1234567890"),
                new Ticket("1111111111", "1111111111"),
                new Ticket("0000000000", "1111111111"),
            ]
        );
    }
}

