import React from "react";
import EmptyFilter from "~/components/EmptyFilterResults";

type Props = {
  searchParams: { callbackUrl: string };
};

export default function Page({ searchParams }: Props) {
  return (
    <EmptyFilter
      title="You need to be logged in to do that"
      subtitle="Please click below to sign in"
      showLogin
      callbackUrl={searchParams.callbackUrl ?? "/"}
    />
  );
}
