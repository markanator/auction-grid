CREATE TABLE IF NOT EXISTS auctions (
    id            uuid PRIMARY KEY,
    auction_end   timestamptz NOT NULL,
    seller        text NOT NULL,
    reserve_price int NOT NULL,
    finished      boolean NOT NULL DEFAULT false
);

CREATE TABLE IF NOT EXISTS bids (
    id         uuid PRIMARY KEY,
    auction_id uuid NOT NULL REFERENCES auctions (id),
    bidder     text NOT NULL,
    bid_time   timestamptz NOT NULL,
    amount     int NOT NULL,
    bid_status text NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_bids_auction_id_amount ON bids (auction_id, amount DESC);
