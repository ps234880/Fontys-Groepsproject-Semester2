create table client
(
    id          int auto_increment
        primary key,
    companyName varchar(255) not null,
    firstName   varchar(255) not null,
    lastName    varchar(255) not null,
    email       varchar(255) not null,
    phoneNumber varchar(255) not null,
    createdAt   datetime     not null,
    updatedAT   datetime     null
);

create table module
(
    id                    int auto_increment
        primary key,
    name                  varchar(255) not null,
    description           varchar(255) null,
    productionTimeInWeeks int          not null,
    createdAt             datetime     not null,
    updatedAt             datetime     null
);

create table role
(
    id   int auto_increment
        primary key,
    name varchar(255) not null
);

create table employee
(
    id          int auto_increment
        primary key,
    role_id     int          not null,
    firstName   varchar(255) not null,
    lastName    varchar(255) not null,
    email       varchar(255) not null,
    phoneNumber varchar(255) not null,
    password    varchar(255) not null,
    theme       varchar(10)  null,
    createdAt   datetime     not null,
    updatedAt   datetime     null,
    constraint role_fk
        foreign key (role_id) references role (id),
    constraint employee_email_uq
        unique (email)
);

create table status
(
    id   int auto_increment
        primary key,
    name varchar(255) not null
);

create table deal
(
    id            int auto_increment
        primary key,
    client_id     int          not null,
    employee_id   int          not null,
    status_id     int          not null,
    waitingOn     varchar(20)  null,
    useCases            varchar(1000) null,
    unfeasibleNote      varchar(1000) null,
    alternativeProposal varchar(1000) null,
    probability   int          not null default 0,
    title         varchar(255) not null,
    estimatedDate datetime     not null,
    createdAt     datetime     not null,
    updatedAt     datetime     null,
    constraint deal_client_id_fk
        foreign key (client_id) references client (id),
    constraint deal_employee_id_fk
        foreign key (employee_id) references employee (id),
    constraint deal_status_id_fk
        foreign key (status_id) references status (id)
);

create table comment
(
    id          int auto_increment
        primary key,
    employee_id int      not null,
    deal_id     int      not null,
    message     text     not null,
    createdAt   datetime not null,
    updatedAt   datetime null,
    constraint comment_employee_id_fk
        foreign key (employee_id) references employee (id),
    constraint comment_deal_id_fk
        foreign key (deal_id) references deal (id)
);

create table deal_module
(
    module_id             int not null,
    deal_id               int not null,
    priceInCents          int null,
    productionTimeInWeeks int null,
    primary key (deal_id, module_id),
    constraint deal_module_module_id_fk
        foreign key (module_id) references module (id),
    constraint deal_module_deal_id_fk
        foreign key (deal_id) references deal (id)
);




create table deal_client
(
    deal_id   int not null,
    client_id int not null,
    primary key (deal_id, client_id),
    constraint deal_client_deal_id_fk
        foreign key (deal_id) references deal (id)
            on delete cascade,
    constraint deal_client_client_id_fk
        foreign key (client_id) references client (id)
);

create table deal_employee
(
    deal_id     int not null,
    employee_id int not null,
    primary key (deal_id, employee_id),
    constraint deal_employee_deal_id_fk
        foreign key (deal_id) references deal (id)
            on delete cascade,
    constraint deal_employee_employee_id_fk
        foreign key (employee_id) references employee (id)
);

create table deal_goal
(
    id          int auto_increment
        primary key,
    deal_id     int          not null,
    description varchar(255) not null,
    createdAt   datetime     not null,
    constraint deal_goal_deal_id_fk
        foreign key (deal_id) references deal (id)
            on delete cascade
);

create table deal_scope
(
    id          int auto_increment
        primary key,
    deal_id     int          not null,
    description varchar(255) not null,
    clientWords varchar(1000) null,
    priority    varchar(10)  not null default 'Medium',
    inScope     tinyint(1)   not null,
    effortLevel varchar(30)  null,
    createdAt   datetime     not null,
    constraint deal_scope_deal_id_fk
        foreign key (deal_id) references deal (id)
            on delete cascade
);

create table saved_filter
(
    id          int auto_increment
        primary key,
    employee_id int          not null,
    name        varchar(100) not null,
    owner       varchar(20)  null,
    stage       varchar(20)  null,
    minProbability int       null,
    deadlineBefore date      null,
    sort        varchar(20)  null,
    createdAt   datetime     not null,
    constraint saved_filter_employee_id_fk
        foreign key (employee_id) references employee (id)
            on delete cascade,
    constraint saved_filter_employee_name_uq
        unique (employee_id, name)
);

create table deal_scope_module
(
    scope_id  int not null,
    module_id int not null,
    primary key (scope_id, module_id),
    constraint deal_scope_module_scope_id_fk
        foreign key (scope_id) references deal_scope (id)
            on delete cascade,
    constraint deal_scope_module_module_id_fk
        foreign key (module_id) references module (id)
);

create table deal_history
(
    id          int auto_increment
        primary key,
    deal_id     int          not null,
    employee_id int          null,
    message     varchar(500) not null,
    createdAt   datetime     not null,
    constraint deal_history_deal_id_fk
        foreign key (deal_id) references deal (id)
            on delete cascade,
    constraint deal_history_employee_id_fk
        foreign key (employee_id) references employee (id)
            on delete set null
);

create table notification
(
    id          int auto_increment
        primary key,
    employee_id int          not null,
    deal_id     int          not null,
    message     varchar(600) not null,
    createdAt   datetime     not null,
    readAt      datetime     null,
    constraint notification_employee_id_fk
        foreign key (employee_id) references employee (id)
            on delete cascade,
    constraint notification_deal_id_fk
        foreign key (deal_id) references deal (id)
            on delete cascade
);
