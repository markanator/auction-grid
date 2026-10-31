import React from "react";
import {
  FieldPath,
  FieldValues,
  UseControllerProps,
  useController,
} from "react-hook-form";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";

type Props<TFieldValues extends FieldValues, TTransformed> = {
  label: string;
  dateFormat?: string;
  showTimeSelect?: boolean;
} & UseControllerProps<TFieldValues, FieldPath<TFieldValues>, TTransformed>;

export default function DateInput<
  TFieldValues extends FieldValues,
  TTransformed = TFieldValues,
>({
  label,
  dateFormat,
  showTimeSelect,
  ...controllerProps
}: Props<TFieldValues, TTransformed>) {
  const { fieldState, field } = useController({
    ...controllerProps,
    defaultValue: "" as any,
  });

  return (
    <div className="block">
      <DatePicker
        name={field.name}
        onBlur={field.onBlur}
        onChange={(value: Date | null) => field.onChange(value)}
        selected={field.value}
        placeholderText={label}
        dateFormat={dateFormat}
        showTimeSelect={showTimeSelect}
        className={`
                        rounded-lg w-full flex flex-col
                        ${
                          fieldState.error
                            ? "bg-red-50 border-red-500 text-red-900"
                            : !fieldState.invalid && fieldState.isDirty
                              ? "bg-green-50 border-green-500 text-green-900"
                              : ""
                        }
                    `}
      />
      {fieldState.error && (
        <div className="text-red-500 text-sm">{fieldState.error.message}</div>
      )}
    </div>
  );
}
