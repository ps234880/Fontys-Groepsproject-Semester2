insert into role (id, name) values (1, 'Sales'), (2, 'Development');

insert into status (id, name) values (1, 'New'), (2, 'In progress'), (3, 'Won'), (4, 'Lost');

-- Demo password for every employee below: sales2dev-demo
insert into employee (id, role_id, firstName, lastName, email, phoneNumber, password, createdAt)
values (1, 1, 'Milan', 'Vermeer', 'milan@example.com', '0612345678', 'PBKDF2-SHA256$100000$2x4HhLVqg0auPlrDzV4M3w==$EhunfQY505/JTw6cMfz/54YETpZ7QHgLjdJt4wOgAcs=', now()),
       (2, 1, 'Lotte', 'Bakker', 'lotte@example.com', '0612345679', 'PBKDF2-SHA256$100000$mcNO24v2IHR7GvpRyMxmyw==$zr+xje2S4lBiSNd7UOtO+164g94YbCenESHIvIDxb8o=', now()),
       (3, 2, 'Sanne', 'de Groot', 'sanne@example.com', '0612345680', 'PBKDF2-SHA256$100000$CVcQaeyhBPXkBQ2AL47LPQ==$3QJqK+wdutforbdaGE3XJ6pTLIUACHGDWr4dMusVA94=', now());

insert into module (name, description, productionTimeInWeeks, createdAt)
values ('auth-gateway', 'OAuth2/OIDC gateway with session management and MFA', 4, now()),
       ('case-tracker', 'Case and status management with configurable stages', 3, now()),
       ('notification-hub', 'Email, SMS and push from one template manager', 2, now());

insert into client (id, companyName, firstName, lastName, email, phoneNumber, createdAt)
values (1, 'Gemeente Tilburg', 'Anouk', 'Jansen', 'anouk@tilburg.example', '0131234567', now()),
       (2, 'Sportbond NL', 'Daan', 'de Wit', 'daan@sportbond.example', '0307654321', now());

insert into deal (client_id, employee_id, status_id, waitingOn, probability, title, estimatedDate, createdAt)
values (1, 1, 2, 'Sales', 70, 'Citizen Portal 2027', '2026-11-15', now()),
       (2, 2, 1, 'Development', 30, 'Member portal', '2026-12-20', now());

insert into deal_module (deal_id, module_id, priceInCents, productionTimeInWeeks) values (1, 1, 1100000, null), (1, 3, 640000, 3);

insert into comment (employee_id, deal_id, message, createdAt)
values (3, 1, 'Login can reuse auth-gateway. Booking appointments needs a custom calendar module, about three weeks of work.', now()),
       (1, 1, 'Thanks. The customer is fine with a redirect for the login. I will ask about the calendar.', now());

insert into deal_employee (deal_id, employee_id) values (1, 3), (1, 2);

insert into deal_goal (deal_id, description, createdAt)
values (1, 'Residents can arrange their affairs with the municipality online', now()),
       (1, 'Fewer phone calls to the service desk', now()),
       (2, 'Members manage their membership and events themselves', now());

insert into deal_scope (id, deal_id, description, clientWords, priority, inScope, effortLevel, createdAt)
values (1, 1, 'Book appointments online', 'Residents must be able to book an appointment at the town hall without calling us.', 'High', 1, 'Custom build required', now()),
       (2, 1, 'Follow the status of an application', 'People want to see where their application is, like a parcel.', 'Medium', 1, 'Minor tweak', now()),
       (3, 1, 'Login with DigiD', 'Everyone has to log in with DigiD, that is a legal requirement.', 'High', 1, 'Ready out-of-the-box', now()),
       (4, 1, 'Online payments', null, 'Low', 0, null, now()),
       (5, 2, 'Member login', 'Members log in with their membership number.', 'High', 1, null, now()),
       (6, 2, 'Event registration', 'Members sign up for tournaments and training days.', 'Medium', 1, null, now()),
       (7, 2, 'Native mobile app', null, 'Low', 0, null, now());

insert into deal_scope_module (scope_id, module_id) values (3, 1), (2, 3);

insert into deal_history (deal_id, employee_id, message, createdAt)
values (1, 1, 'created the deal', now() - interval 3 day),
       (1, 3, 'rated the effort of a requirement as Custom build required', now() - interval 2 day),
       (1, 1, 'set whose turn it is to Sales', now() - interval 1 day),
       (2, 2, 'created the deal', now() - interval 1 day);

insert into notification (employee_id, deal_id, message, createdAt)
values (3, 2, 'Lotte Bakker created the deal Member portal', now() - interval 1 day);

update deal
set useCases = 'Residents book an appointment online. Staff see the planned appointments in one overview.'
where id = 1;
