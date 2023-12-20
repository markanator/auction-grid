import React from "react";
import { CarFront } from "lucide-react";
import SearchInput from "./SearchInput";
import Logo from "./Logo";

function Navbar() {
  return (
    <header className="sticky top-0 z-50 flex justify-between bg-white p-5 items-center text-gray-800 shadow-md">
      <Logo />
      <div className="w-max">
        <SearchInput />
      </div>
      <div>Login</div>
    </header>
  );
}

export default Navbar;
