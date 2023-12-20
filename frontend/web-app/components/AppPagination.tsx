"use client";
import React, { useState } from "react";
import { Pagination as FBPagination } from "flowbite-react";

type Props = {
  currentPage: number;
  totalPages: number;
  onPageChange: (page: number) => void;
};

function AppPagination({ currentPage, totalPages, onPageChange }: Props) {
  return (
    <FBPagination
      currentPage={currentPage}
      onPageChange={onPageChange}
      totalPages={totalPages}
      layout="pagination"
      showIcons
      className="text-blue-500 mb-5"
    />
  );
}

export default AppPagination;
