"use client";
import { Button, ButtonGroup } from "flowbite-react";
import {
  ArrowUpAZ,
  CalendarClock,
  CalendarPlus,
  Goal,
  Radio,
  Timer,
} from "lucide-react";
import { useParamsStore } from "~/hooks/useParamsStore";

const pageSizeButtons = [4, 8, 12];

const orderButtons = [
  {
    label: "Alphabetical",
    icon: ArrowUpAZ,
    value: "make",
  },
  {
    label: "End date",
    icon: CalendarClock,
    value: "endingSoon",
  },
  {
    label: "Recently added",
    icon: CalendarPlus,
    value: "new",
  },
];

const filterButtons = [
  {
    label: "Live Auctions",
    icon: Radio,
    value: "live",
  },
  {
    label: "Ending < 6 hours",
    icon: Timer,
    value: "endingSoon",
  },
  {
    label: "Completed",
    icon: Goal,
    value: "finished",
  },
];

function Filters() {
  const pageSize = useParamsStore((state) => state.pageSize);
  const orderBy = useParamsStore((state) => state.orderBy);
  const filterBy = useParamsStore((state) => state.filterBy);
  const setParams = useParamsStore((state) => state.setParams);

  return (
    <div className="flex justify-between items-center mb-4">
      <div>
        <span className="uppercase text-sm text-gray-500 mr-2">Filter by</span>
        <ButtonGroup>
          {filterButtons.map(({ label, icon: Icon, value }) => (
            <Button
              key={value}
              onClick={() => setParams({ filterBy: value })}
              color={`${filterBy === value ? "red" : "gray"}`}
            >
              <Icon className="mr-3 h-4 w-4" />
              {label}
            </Button>
          ))}
        </ButtonGroup>
      </div>
      <div>
        <span className="uppercase text-sm text-gray-500 mr-2">Order by</span>
        <ButtonGroup>
          {orderButtons.map(({ label, icon: Icon, value }) => (
            <Button
              key={value}
              onClick={() => setParams({ orderBy: value })}
              color={`${orderBy === value ? "red" : "gray"}`}
            >
              <Icon className="mr-3 h-4 w-4" />
              {label}
            </Button>
          ))}
        </ButtonGroup>
      </div>
      <div>
        <span className="uppercase text-sm text-gray-500 mr-2">Page size</span>
        <ButtonGroup>
          {pageSizeButtons.map((value, i) => (
            <Button
              key={i}
              onClick={() => setParams({ pageSize: value })}
              color={`${pageSize === value ? "red" : "gray"}`}
              className="focus:ring-0"
            >
              {value}
            </Button>
          ))}
        </ButtonGroup>
      </div>
    </div>
  );
}

export default Filters;
